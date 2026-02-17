namespace leetcodeProblem_TwoSum
{
    public class Solution
    {
        public int[] TwoSum(int[] nums, int target)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] + nums[j] == target)
                        return [i, j];
                }
            }
            return [-1, -1];


        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution s = new Solution();
            var nums = new int[] { 2, 7, 11, 15 };
            int target = 9;
            var result = s.TwoSum(nums,target);
            for(int i =0; i<2;i++)
                Console.Write(result[i]+" ");
        }
    }
}
