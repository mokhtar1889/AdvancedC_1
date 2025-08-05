namespace AdvancedC_1
{
    public class Range <T>: IComparable
    {
        public int Maximum { get; set; }

        public int Minimum { get; set; }

        public Range() { 
        }
        public Range(int maximum, int minimum)
        {
            Maximum = maximum;
            Minimum = minimum;
        }

        public bool IsValueInRange(int value) {

            if (value != 0 && value > 0) {

                if (Minimum <= value || value <= Maximum)
                {

                    return true;
                }

                else { 
                
                    return false;
                }
                
            }
            return false;
        }

        public int Length(int maximum , int minimum) { 
        
            return Maximum - Minimum;
        }

        public int CompareTo(object? obj)
        {
            Range<T>? range = (Range<T>?)obj;
            if (obj is not null) {

                if ((Maximum - Minimum) > (range?.Maximum - range?.Minimum))

                    return 1;

                else if ((Maximum - Minimum) < (range?.Maximum - range?.Minimum))

                    return -1;
                else

                    return 0;
            
            }
            else
                return 0;

        }
    }
}
