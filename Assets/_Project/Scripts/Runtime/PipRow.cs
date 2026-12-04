using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>A row of pips: the first ones lit, the rest dark.</summary>
    public class PipRow : MonoBehaviour
    {
        [SerializeField] Image pipTemplate;
        [SerializeField] Color full = new(0.82f, 0.16f, 0.16f);
        [SerializeField] Color empty = new(0.1f, 0.1f, 0.16f, 0.8f);

        Image[] _pips;

        public void Build(int count)
        {
            _pips = new Image[count];
            for (int i = 0; i < count; i++)
                _pips[i] = i == 0 ? pipTemplate : Instantiate(pipTemplate, pipTemplate.transform.parent);
        }

        public void Show(int lit)
        {
            if (_pips == null) return;
            for (int i = 0; i < _pips.Length; i++) _pips[i].color = i < lit ? full : empty;
        }
    }
}
