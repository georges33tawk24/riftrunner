namespace RiftRunner.Progression
{
public static class StageRatingModel
{
    public static int Calculate(bool completed, bool metHealthGoal, bool collectedFragment)
    {
        if (!completed)
        {
            return 0;
        }

        int rating = 1;
        if (metHealthGoal)
        {
            rating++;
        }

        if (collectedFragment)
        {
            rating++;
        }

        return rating;
    }
}
}
