namespace DiceTower.Shared {
    /// <summary>
    /// The type of the currency. Each currency here is persistent between runs
    /// These values consists only in two character to be used as currency id in Playfab
    /// </summary>
    public enum CurrencyType {
        None = 0,

        CO = 1, // Coin
        HC = 2, // HardCurrency (maybe gem)
        
        KY = 10, // Key,

        LT = 20, // Leather 
        WO = 21, // Wood 
        IR = 22, // Iron 
        DM = 23, // Diamond 
    }
}
