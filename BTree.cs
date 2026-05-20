namespace BtreeGhoul
{
    internal class BTree
    {
        private BTreeNode Root { get; set; }
        private int T { get; set; }
        private int OperationsCount { get; set; }

        public BTree(int t)
        {
            Root = null;
            T = t;
            OperationsCount = 0;
        }

        public int Insert(int key)
        {
            OperationsCount = 0;
            if (Root == null)
            {
                Root = new BTreeNode(T, true);
                Root.Keys[0] = key;
                Root.NumKeys = 1;
                return ++OperationsCount;
            }

            if (Root.NumKeys == 2 * T - 1)
            {
                BTreeNode newRoot = new BTreeNode(T, false);
                newRoot.Children[0] = Root;
                SplitChild(newRoot, 0);
                Root = newRoot;
                OperationsCount++;
            }
            InsertNonFull(Root, key);
            return OperationsCount;
        }

        private void InsertNonFull(BTreeNode node, int key)
        {
            int i = node.NumKeys - 1;
            if (node.IsLeaf)
            {
                while (i >= 0 && key < node.Keys[i])
                {
                    node.Keys[i + 1] = node.Keys[i];
                    i--;
                    OperationsCount++;
                }
                node.Keys[i + 1] = key;
                node.NumKeys++;
                OperationsCount++;
            }
            else
            {
                while (i >= 0 && key < node.Keys[i])
                {
                    i--;
                    OperationsCount++;
                }
                i++;

                if (node.Children[i].NumKeys == 2 * T - 1)
                {
                    SplitChild(node, i);
                    if (key > node.Keys[i])
                        i++;
                    OperationsCount++;
                }
                InsertNonFull(node.Children[i], key);
            }
        }

        private void SplitChild(BTreeNode parent, int index)
        {
            BTreeNode child = parent.Children[index];
            BTreeNode newNode = new BTreeNode(T, child.IsLeaf);
            newNode.NumKeys = T - 1;

            for (int j = 0; j < T - 1; j++)
            {
                newNode.Keys[j] = child.Keys[j + T];
                OperationsCount++;
            }

            if (!child.IsLeaf)
            {
                for (int j = 0; j < T; j++)
                {
                    newNode.Children[j] = child.Children[j + T];
                    OperationsCount++;
                }
            }

            child.NumKeys = T - 1;

            for (int j = parent.NumKeys; j >= index + 1; j--)
            {
                parent.Children[j + 1] = parent.Children[j];
                OperationsCount++;
            }
            parent.Children[index + 1] = newNode;

            for (int j = parent.NumKeys - 1; j >= index; j--)
            {
                parent.Keys[j + 1] = parent.Keys[j];
                OperationsCount++;
            }
            parent.Keys[index] = child.Keys[T - 1];
            parent.NumKeys++;
            OperationsCount++;
        }

        public int Search(int key)
        {
            OperationsCount = 0;
            BTreeNode result = Root?.Search(key);
            if (result != null)
            {
                OperationsCount++;
                return OperationsCount;
            }
            return OperationsCount;
        }

        public int Delete(int key)
        {
            OperationsCount = 0;
            if (Root == null)
                return OperationsCount;

            DeleteKey(Root, key);
            if (Root.NumKeys == 0 && !Root.IsLeaf)
            {
                Root = Root.Children[0];
                OperationsCount++;
            }
            return OperationsCount;
        }

        private void DeleteKey(BTreeNode node, int key)
        {
            int index = 0;
            while (index < node.NumKeys && key > node.Keys[index])
            {
                index++;
                OperationsCount++;
            }

            if (index < node.NumKeys && key == node.Keys[index])
            {
                if (node.IsLeaf)
                {
                    for (int i = index; i < node.NumKeys - 1; i++)
                    {
                        node.Keys[i] = node.Keys[i + 1];
                        OperationsCount++;
                    }
                    node.NumKeys--;
                    OperationsCount++;
                }
                else


                {
                    if (node.Children[index].NumKeys >= T)
                    {
                        BTreeNode predecessor = GetPredecessor(node, index);
                        node.Keys[index] = predecessor.Keys[predecessor.NumKeys - 1];
                        DeleteKey(node.Children[index], node.Keys[index]);
                        OperationsCount++;
                    }
                    else if (node.Children[index + 1].NumKeys >= T)
                    {
                        BTreeNode successor = GetSuccessor(node, index);
                        node.Keys[index] = successor.Keys[0];
                        DeleteKey(node.Children[index + 1], node.Keys[index]);
                        OperationsCount++;
                    }
                    else
                    {
                        MergeChildren(node, index);
                        DeleteKey(node.Children[index], key);
                        OperationsCount++;
                    }
                }
            }
            else
            {
                if (node.IsLeaf)
                    return;

                bool isLastChild = (index == node.NumKeys);
                BTreeNode child = isLastChild ? node.Children[index] : node.Children[index];

                if (child.NumKeys < T)
                {
                    if (index > 0 && node.Children[index - 1].NumKeys >= T)
                    {
                        BorrowFromLeft(node, index);
                        OperationsCount++;
                    }
                    else if (index < node.NumKeys && node.Children[index + 1].NumKeys >= T)
                    {
                        BorrowFromRight(node, index);
                        OperationsCount++;
                    }
                    else
                    {
                        if (index < node.NumKeys)
                        {
                            MergeChildren(node, index);
                            OperationsCount++;
                        }
                        else
                        {
                            MergeChildren(node, index - 1);
                            OperationsCount++;
                        }
                        child = index > node.NumKeys ? node.Children[node.NumKeys] : node.Children[index];
                    }
                }
                DeleteKey(child, key);
            }
        }

        private BTreeNode GetPredecessor(BTreeNode node, int index)
        {
            BTreeNode current = node.Children[index];
            while (!current.IsLeaf)
            {
                current = current.Children[current.NumKeys];
                OperationsCount++;
            }
            return current;
        }

        private BTreeNode GetSuccessor(BTreeNode node, int index)
        {
            BTreeNode current = node.Children[index + 1];
            while (!current.IsLeaf)
            {
                current = current.Children[0];
                OperationsCount++;
            }
            return current;
        }

        private void MergeChildren(BTreeNode parent, int index)
        {
            BTreeNode leftChild = parent.Children[index];
            BTreeNode rightChild = parent.Children[index + 1];

            leftChild.Keys[T - 1] = parent.Keys[index];
            for (int i = 0; i < rightChild.NumKeys; i++)
            {
                leftChild.Keys[T + i] = rightChild.Keys[i];
                OperationsCount++;
            }

            if (!leftChild.IsLeaf)
            {
                for (int i = 0; i <= rightChild.NumKeys; i++)
                {
                    leftChild.Children[T + i] = rightChild.Children[i];
                    OperationsCount++;
                }
            }

            for (int i = index + 1; i < parent.NumKeys; i++)
            {
                parent.Keys[i - 1] = parent.Keys[i];
                OperationsCount++;
            }

            for (int i = index + 2; i <= parent.NumKeys; i++)
            {
                parent.Children[i - 1] = parent.Children[i];
                OperationsCount++;
            }

            leftChild.NumKeys += rightChild.NumKeys + 1;
            parent.NumKeys--;
            OperationsCount++;
        }

        private void BorrowFromLeft(BTreeNode parent, int index)
        {
            BTreeNode child = parent.Children[index];
            BTreeNode leftSibling = parent.Children[index - 1];

            for (int i = child.NumKeys - 1; i >= 0; i--)
            {
                child.Keys[i + 1] = child.Keys[i];
                OperationsCount++;
            }

            if (!child.IsLeaf)
            {
                for (int i = child.NumKeys; i >= 0; i--)
                {
                    child.Children[i + 1] = child.Children[i];
                    OperationsCount++;
                }
            }

            child.Keys[0] = parent.Keys[index - 1];
            if (!child.IsLeaf)
            {
                child.Children[0] = leftSibling.Children[leftSibling.NumKeys];
                OperationsCount++;
            }

            parent.Keys[index - 1] = leftSibling.Keys[leftSibling.NumKeys - 1];
            child.NumKeys++;
            leftSibling.NumKeys--;
            OperationsCount++;
        }

        private void BorrowFromRight(BTreeNode parent, int index)
        {
            BTreeNode child = parent.Children[index];
            BTreeNode rightSibling = parent.Children[index + 1];

            child.Keys[child.NumKeys] = parent.Keys[index];
            if (!child.IsLeaf)
            {
                child.Children[child.NumKeys + 1] = rightSibling.Children[0];
                OperationsCount++;
            }

            parent.Keys[index] = rightSibling.Keys[0];
            for (int i = 1; i < rightSibling.NumKeys; i++)
            {
                rightSibling.Keys[i - 1] = rightSibling.Keys[i];
                OperationsCount++;
            }

            if (!rightSibling.IsLeaf)
            {
                for (int i = 1; i <= rightSibling.NumKeys; i++)
                {
                    rightSibling.Children[i - 1] = rightSibling.Children[i];
                    OperationsCount++;
                }
            }

            child.NumKeys++;
            rightSibling.NumKeys--;
            OperationsCount++;
        }
    }
}
