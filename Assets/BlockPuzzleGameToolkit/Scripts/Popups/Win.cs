// // ©2015 - 2024 Candy Smith
// // All rights reserved
// // Redistribution of this software is strictly not allowed.
// // Copy of this software can be obtained from unity asset store only.
// // THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// // IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// // FITNESS FOR A PARTICULAR PURPOSE AND NON-INFRINGEMENT. IN NO EVENT SHALL THE
// // AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// // LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// // OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// // THE SOFTWARE.

using BlockPuzzleGameToolkit.Scripts.GUI;
using BlockPuzzleGameToolkit.Scripts.Services;
using BlockPuzzleGameToolkit.Scripts.System;
using TMPro;

namespace BlockPuzzleGameToolkit.Scripts.Popups
{
    public class Win : Popup
    {
        public CustomButton nextLevelButton;
        public TextMeshProUGUI coinsText;
        public TextMeshProUGUI levelRewardText;

        private void OnEnable()
        {
            if (coinsText != null)
            {
                coinsText.text = DataSaverBridge.GetCoins().ToString();
            }

            if (levelRewardText != null && GameManager.instance != null)
            {
                levelRewardText.text = "+" + GameManager.instance.GameSettings
                    .adventureLevelCompleteReward.ToString();
            }
        }

        protected override void Awake()
        {
            base.Awake();
            nextLevelButton.onClick.AddListener(() =>
            {
                StopInteration();

                if (GameDataManager.HasMoreLevels())
                {
                    GameManager.instance.NextLevel();
                }
                else
                {
                    GameManager.instance.MainMenu();
                }
                Close();
            });
            closeButton.onClick.AddListener(() => GameManager.instance.OpenMap());
        }
    }
}
