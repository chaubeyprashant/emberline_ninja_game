using System;

namespace Emberline.Core
{
    /// <summary>Where cooldowns persist. PlayerPrefs in the game, a dictionary in checks.</summary>
    public interface IAdStore
    {
        long Get(string key);
        void Set(string key, long value);
        void Save();
    }

    /// <summary>
    /// Per-placement cooldowns and daily caps that survive restarts. There is no
    /// trusted server clock, so the rules only limit what a changed clock can do:
    /// turning it back never refills a cap or shortens a cooldown, and a clock
    /// more than two days behind the last use restarts the cooldown from now
    /// instead of locking the offer for good.
    /// </summary>
    public class AdLedger
    {
        private const long RebaseAfter = 48 * 3600;
        private static readonly DateTime Epoch = new(1970, 1, 1);

        private readonly IAdStore _store;
        private readonly Func<DateTime> _utcNow;
        private readonly Func<DateTime> _localNow;

        public readonly struct Status
        {
            public readonly bool Available, CapReached;
            public readonly long SecondsLeft;
            public Status(bool capReached, long secondsLeft)
            {
                CapReached = capReached;
                SecondsLeft = secondsLeft;
                Available = !capReached && secondsLeft <= 0;
            }
        }

        public AdLedger(IAdStore store, Func<DateTime> utcNow = null, Func<DateTime> localNow = null)
        {
            _store = store;
            _utcNow = utcNow ?? (() => DateTime.UtcNow);
            _localNow = localNow ?? (() => DateTime.Now);
        }

        private long Now => (long)(_utcNow() - Epoch).TotalSeconds;
        private long Today => (long)(_localNow().Date - Epoch).TotalDays;

        public Status Check(string key, int cooldownSeconds, int dailyCap)
        {
            var now = Now;
            var last = _store.Get(key + "_last");
            if (last - now > RebaseAfter)
            {
                last = now;
                _store.Set(key + "_last", now);
                _store.Set(key + "_day", Today);
                _store.Save();
            }
            // A day earlier than the stored one is a rolled-back clock: same day.
            var used = Today > _store.Get(key + "_day") ? 0 : _store.Get(key + "_count");
            var left = last == 0 || cooldownSeconds <= 0
                ? 0 : cooldownSeconds - Math.Max(0, now - last);
            return new Status(dailyCap > 0 && used >= dailyCap, Math.Max(0, left));
        }

        public void Record(string key)
        {
            var today = Today;
            var day = _store.Get(key + "_day");
            var used = today > day ? 0 : _store.Get(key + "_count");
            _store.Set(key + "_day", Math.Max(today, day));
            _store.Set(key + "_count", used + 1);
            _store.Set(key + "_last", Now);
            _store.Save();
        }
    }

    /// <summary>
    /// One shown rewarded ad. It settles exactly once, however often the SDK
    /// fires, and only an earned-reward callback can make it a success. A reward
    /// callback may trail the close callback, so a close without one waits for the
    /// owner to call <see cref="Settle"/> after a short grace period.
    /// </summary>
    public class AdShowSession
    {
        private readonly Action<bool> _done;
        public bool Earned { get; private set; }
        public bool Closed { get; private set; }
        public bool Settled { get; private set; }
        public bool Opened { get; set; }

        public AdShowSession(Action<bool> done) => _done = done;

        public void Earn()
        {
            if (Settled) return;
            Earned = true;
            if (Closed) Settle();
        }

        public void Close()
        {
            if (Settled) return;
            Closed = true;
            if (Earned) Settle();
        }

        public void Settle()
        {
            if (Settled) return;
            Settled = true;
            _done?.Invoke(Earned);
        }
    }

    /// <summary>In-session interstitial pacing; the ledger holds the persisted half.</summary>
    public class InterstitialPacer
    {
        private double _lastFullScreenAt = double.NegativeInfinity;
        public int Missions { get; private set; }
        public int ShownThisSession { get; private set; }

        public void MissionCompleted() => Missions++;
        public void FullScreenEnded(double now) => _lastFullScreenAt = now;

        public bool Due(double now, int everyMissions, int cooldownSeconds, int perSession) =>
            Missions >= everyMissions && ShownThisSession < perSession
            && now - _lastFullScreenAt >= cooldownSeconds;

        public void Shown()
        {
            Missions = 0;
            ShownThisSession++;
        }
    }
}
