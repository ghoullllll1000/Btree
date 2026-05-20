namespace BtreeGhoul
{
    public class BTreeNode
    {
        public int[] Keys { get; set; }
        public BTreeNode[] Children { get; set; }
        public int NumKeys { get; set; }
        public bool IsLeaf { get; set; }
        public int T { get; set; } // Минимальная степень

        public BTreeNode(int t, bool isLeaf)
        {
            T = t;
            IsLeaf = isLeaf;
            Keys = new int[2 * t - 1];
            Children = new BTreeNode[2 * t];
            NumKeys = 0;
        }

        public BTreeNode Search(int key)
        {
            int i = 0;
            while (i < NumKeys && key > Keys[i])
                i++;

            if (i < NumKeys && Keys[i] == key)
                return this;

            if (IsLeaf)
                return null;

            return Children[i].Search(key);
        }
    }
}
