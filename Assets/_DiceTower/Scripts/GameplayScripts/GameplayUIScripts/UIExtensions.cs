using System.Collections;
using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts {
    public static class UIExtensions {
        public static void LinealFade(this TMP_Text _this, string _text = null, float _startFade = 0.75f, float _displayTime = 2, float _endFade = 0.75f) {
            if (_this == null) return;

            _this.alpha = 0;
            _this.text = _text ?? _this.text;
            _this.StartCoroutine(LinealFade());

            IEnumerator LinealFade() {
                yield return Fade(_startFade, 1);
                yield return new WaitForSeconds(_displayTime);
                yield return Fade(_endFade, 0);

                IEnumerator Fade(float _fade, float _alpha) {
                    var timeTranscurred = 0f;
                    var currentAlpha = _this.alpha;

                    while (timeTranscurred < _fade) {
                        _this.alpha = Mathf.Lerp(
                            currentAlpha,
                            _alpha,
                            timeTranscurred != 0 ? timeTranscurred / _fade : 0);
                        yield return new WaitForEndOfFrame();
                        timeTranscurred += Time.deltaTime;
                    }
                }
            }
        }
    }
}
