using System;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
   public static CoinManager Instance{get; private set;}
   
   public event Action<int> OnCoinsChanged;
   
   [SerializeField] private int startingCoins = 100;

   private const string COINS_KEY = "secureKey";

   private int _coins;
   
   public int Coins =>  _coins;

   private void Awake()
   {
      if (Instance != null && Instance != this)
      {
         Destroy(gameObject);
         return;
      }

      Instance = this;
      DontDestroyOnLoad(gameObject);

      LoadCoins();
   }

   private void LoadCoins()
   {
      _coins = PlayerPrefs.GetInt(COINS_KEY, startingCoins);
   }
   
   public  void AddCoins(int amount)
   {
     if(amount <= 0) return;
      _coins += amount;
      SaveCoins();
      OnCoinsChanged?.Invoke(_coins);
   }

   private void SaveCoins()
   {
      PlayerPrefs.SetInt(COINS_KEY, _coins);
      PlayerPrefs.Save();
   }

   public bool SpendCoins(int amount)
   {
      if (amount <= 0 || _coins < amount) return false;
         _coins -= amount;
         SaveCoins();
         OnCoinsChanged?.Invoke(_coins);
         return true;
   }
   
   public bool CanAfford(int amount) => _coins >= amount;

   public void ResetCoins()
   {
      _coins = startingCoins;
      SaveCoins();
      OnCoinsChanged?.Invoke(_coins);
   }
   
}
