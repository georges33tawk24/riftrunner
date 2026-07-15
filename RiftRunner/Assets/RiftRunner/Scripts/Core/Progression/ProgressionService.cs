using System;

namespace RiftRunner.Progression
{
public sealed class ProgressionService
{
    private readonly PlayerProgressData data;

    public ProgressionService(PlayerProgressData progress)
    {
        if (progress == null)
        {
            throw new ArgumentNullException(nameof(progress));
        }

        data = SaveSanitizer.Sanitize(progress);
    }

    public PlayerProgressData Data
    {
        get { return data.Copy(); }
    }

    public void RecordStageCompletion(int stageNumber, bool metHealthGoal, bool collectedFragment)
    {
        ProgressionValidation.ValidateStageNumber(stageNumber, nameof(stageNumber));
        if (stageNumber > data.HighestUnlockedStage)
        {
            throw new InvalidOperationException("A stage must be unlocked before it can be completed.");
        }

        int[] ratings = data.StageRatings;
        int newRating = StageRatingModel.Calculate(true, metHealthGoal, collectedFragment);
        int ratingIndex = stageNumber - 1;
        if (newRating > ratings[ratingIndex])
        {
            ratings[ratingIndex] = newRating;
            data.StageRatings = ratings;
        }

        if (stageNumber == data.HighestUnlockedStage && stageNumber < PlayerProgressData.StageCount)
        {
            data.HighestUnlockedStage = stageNumber + 1;
        }

        if (stageNumber == 3)
        {
            data.JetpackUnlocked = true;
        }
    }

    public void AddCurrency(int coins, int energyShards)
    {
        if (coins < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(coins));
        }

        if (energyShards < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(energyShards));
        }

        int newCoins;
        int newEnergyShards;
        checked
        {
            newCoins = data.Coins + coins;
            newEnergyShards = data.EnergyShards + energyShards;
        }

        data.Coins = newCoins;
        data.EnergyShards = newEnergyShards;
    }

    public bool TrySpendCoins(int coins)
    {
        if (coins < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(coins));
        }

        if (coins > data.Coins)
        {
            return false;
        }

        data.Coins -= coins;
        return true;
    }

    public bool TryUpgradeWeapon(int weaponIndex, int coinCost)
    {
        if (weaponIndex < 0 || weaponIndex >= PlayerProgressData.WeaponCount)
        {
            throw new ArgumentOutOfRangeException(nameof(weaponIndex));
        }

        if (coinCost < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(coinCost));
        }

        int[] levels = data.WeaponLevels;
        if (levels[weaponIndex] >= 20 || !TrySpendCoins(coinCost))
        {
            return false;
        }

        levels[weaponIndex]++;
        data.WeaponLevels = levels;
        return true;
    }

    public void UnlockHammer()
    {
        data.HammerUnlocked = true;
    }

}
}
