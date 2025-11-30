using System;
using Minigames.Views.Buttons;
using UnityEngine;

public class MoneyCheat : MonoBehaviour
{
   [SerializeField] private ObservedButton _button;

   private void Awake()
   {
      _button.Clicked += AddMoney;
   }

   private void AddMoney()
   {
      PlayerStats.Money = 999999;
   }
}