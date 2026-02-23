namespace parallel_vectors
{
    internal class Program
    {
        static void Random_and_zero(int[] a, int[]b) {
        static int Position_finder(int position_searched, int[] result_vector,int quota)
        {
            for(int i = 0; i < result_vector.Length; i++)
            {
                if(result_vector[i] >= quota)
                {
                    return i+1;
                }

            }
            return 0;



            return 0;   
        }
        static void Result_vector_calculator(int[] sample_vector, int[] result_vector) 
        {
                int summer = 0;
            for (int i = 0; i < sample_vector.Length; i++)
            {
                    summer+=sample_vector[i];
                    result_vector[i] = summer;
            }
        
        }
        static void Main(string[] args)
        {
            int[] sample_vector = new int[12];
            int[] result_vector = new int[12];
            Console.WriteLine("insert this years' gains twin");
            for (int i = 0; i < sample_vector.Length; i++)
            {

                sample_vector[i]=Convert.ToInt32(Console.ReadLine());
                

            }
            result_vector=(sample_vector, result_vector)); 
               
        }
    }
}
