    public class Tree
    {
        private int[] _tree;
        private int _n = 0;
        public Tree(int max)
        {
            _n = max + 1;
            _tree = new int[_n*2];
        }

        public void Update(int val)
        {
            val += _n;
            int index = val;
            _tree[index] += 1;
            for (int i = val; i > 1;)
            {
                i /= 2;
                _tree[i] = _tree[i*2] + _tree[(i*2)+1];
            }
        }

        public int FindLeaft(int val)
        {
            int l = 0 + _n;
            int r = (val-1) +_n;
            int ans = 0;
            while (l <= r)
            {
                if (l % 2 == 1)
                {
                    ans += _tree[l];
                    l++;
                }

                if (r % 2 == 0)
                {
                    ans += _tree[r];
                    r--;
                }
                l /= 2;
                r /= 2;
            }
            return ans;
        }
        public int FindRghite(int val)
        {
            int l = val + 1 + _n ;
            int r = (_n - 1) +_n;
            int ans = 0;
            while (l <= r)
            {
                if (l % 2 == 1)
                {
                    ans += _tree[l];
                    l++;
                }

                if (r % 2 == 0)
                {
                    ans += _tree[r];
                    r--;
                }

                l /= 2;
                r /= 2;
            }
            return ans;
        }
    }

    public class Program
    {
        public static int Main()
        {
            int[] arr = {1,5,6,2};
            int max = arr.Max();
            Tree tree = new Tree(max);
            int cost = 0;
            int mod = 1000000007;
            foreach (var val in arr)
            {
                int l = tree.FindLeaft(val);
                int r = tree.FindRghite(val);

                cost += Math.Min(l, r);
                tree.Update(val);
            }
            return cost;
        }
    }