using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace View
{
    public class DieView : MonoBehaviour
    {
        [SerializeField]
        private GameController _gameController;

        [SerializeField]
        private TextMeshProUGUI _resultText;

        [SerializeField]
        private Button _rollButton;

        private void Start()
        {
            _rollButton.onClick.AddListener(OnRollButtonClicked);
        }

        private void OnRollButtonClicked()
        {
            var result = _gameController.RollDie();
            _resultText.text = result.ToString();
        }
    }
}