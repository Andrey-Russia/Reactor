using CoinGame.Economy;
using UnityEditor;
using UnityEngine;

namespace CoinGame.Editor
{
    [CustomEditor(typeof(WalletManager))]
    public sealed class WalletManagerEditor : UnityEditor.Editor
    {
        private int _amount = 1;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Управление балансом",EditorStyles.boldLabel);

            _amount = EditorGUILayout.IntField("Сумма", _amount);

            WalletManager wallet = (WalletManager)target;

            using (new EditorGUI.DisabledScope(!Application.isPlaying))
            {
                if (GUILayout.Button("Начислить"))
                {
                    wallet.Add(_amount);
                }

                if (GUILayout.Button("Списать"))
                {
                    wallet.TrySpend(_amount);
                }
            }
        }
    }
}