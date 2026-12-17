using System.Collections;
using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A door that wants its flames lit in order. The chamber shows the order itself, flame by flame,
    /// until the first stone is struck; a wrong stone puts them all out and it is shown again.
    /// Nothing here hurts: the puzzle is looking.
    /// </summary>
    public class SealStones : MonoBehaviour
    {
        public Breakable[] stones;
        public GameObject[] flames;
        [Tooltip("Stone indices, in the order they must be struck. No stone twice.")]
        public int[] order;
        public GameObject door;

        public bool Solved { get; private set; }
        public static int SolvedCount, Mistakes;

        private int _at;
        private float _touched;
        private Coroutine _show;

        /// <summary>The stone to strike next (the test bot has watched the flames).</summary>
        public Transform Next => Solved ? null : stones[order[_at]].transform;

        private void OnEnable()
        {
            for (var i = 0; i < stones.Length; i++) { stones[i].seal = this; stones[i].index = i; }
            Dark();
            _show = StartCoroutine(Show());
        }

        private void Dark() { foreach (var f in flames) f.SetActive(false); }

        private IEnumerator Show()
        {
            while (true)
            {
                yield return new WaitForSeconds(1.1f);
                foreach (var i in order)
                {
                    flames[i].SetActive(true);
                    if (Near()) Sfx3D.Creak(flames[i].transform.position, 0.35f);
                    yield return new WaitForSeconds(0.6f);
                    flames[i].SetActive(false);
                    yield return new WaitForSeconds(0.15f);
                }
            }
        }

        private bool Near() => SceneRefs.Motor != null && Mathf.Abs(SceneRefs.Motor.transform.position.x - transform.position.x) < 14f;

        public void Touch(int index)
        {
            // One swing is one answer, and a stone already lit does not mind being struck again.
            if (Solved || Time.time - _touched < 0.3f) return;
            for (var i = 0; i < _at; i++) if (order[i] == index) return;
            _touched = Time.time;
            if (_show != null) { StopCoroutine(_show); _show = null; Dark(); for (var i = 0; i < _at; i++) flames[order[i]].SetActive(true); }
            if (order[_at] != index)
            {
                Mistakes++;
                _at = 0;
                Dark();
                SectionRuntime.Say("THE FLAMES GO OUT — WATCH THE ORDER");
                Sfx3D.ImpactAt(stones[index].transform.position + Vector3.up, Sfx3D.ImpactKind.Heavy, 0.7f);
                _show = StartCoroutine(Show());
                return;
            }
            flames[index].SetActive(true);
            UI.FxPools.Embers(flames[index].transform.position, 12);
            Sfx3D.ImpactAt(stones[index].transform.position + Vector3.up, Sfx3D.ImpactKind.Blade, 0.8f);
            if (++_at < order.Length) return;
            Solved = true;
            SolvedCount++;
            foreach (var s in stones) s.Settle();
            SectionRuntime.Say("THE SEAL GIVES WAY");
            StartCoroutine(Open());
        }

        private IEnumerator Open()
        {
            var from = door.transform.position;
            Sfx3D.Creak(from, 1f);
            SceneRefs.Rig?.Shake(3f, 0.5f);
            for (var t = 0f; t < 1.1f; t += Time.deltaTime)
            {
                door.transform.position = from + Vector3.down * (6.2f * t * t / 1.21f);
                yield return null;
            }
            door.SetActive(false);
        }
    }
}
