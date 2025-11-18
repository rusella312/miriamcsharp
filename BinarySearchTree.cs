using System;
using System.Collections.Generic;
using System.Linq;

namespace ArbolesBinariosWebApp
{
    // 1. Estructura Base (Clase Node)
    public class Node<T> where T : IComparable<T>
    {
        public T Value { get; set; }
        public Node<T>? Left { get; set; }
        public Node<T>? Right { get; set; }

        public Node(T value)
        {
            Value = value;
        }
    }

    public class BinarySearchTree
    {
        public Node<int>? Root { get; private set; }

        // 1. Inserción
        public void Insert(int value)
        {
            Root = InsertRec(Root, value);
        }

        private Node<int> InsertRec(Node<int>? root, int value)
        {
            if (root == null)
            {
                root = new Node<int>(value);
                return root;
            }

            if (value < root.Value)
            {
                root.Left = InsertRec(root.Left, value);
            }
            else if (value > root.Value)
            {
                root.Right = InsertRec(root.Right, value);
            }

            return root;
        }

        // 2. Buscar
        public bool Search(int value)
        {
            return SearchRec(Root, value);
        }

        private bool SearchRec(Node<int>? root, int value)
        {
            if (root == null)
            {
                return false;
            }

            if (root.Value == value)
            {
                return true;
            }

            return value < root.Value
                ? SearchRec(root.Left, value)
                : SearchRec(root.Right, value);
        }

        // 4. Borrar
        public void Delete(int value)
        {
            Root = DeleteRec(Root, value);
        }

        private Node<int>? DeleteRec(Node<int>? root, int value)
        {
            if (root == null) return root;

            if (value < root.Value)
            {
                root.Left = DeleteRec(root.Left, value);
            }
            else if (value > root.Value)
            {
                root.Right = DeleteRec(root.Right, value);
            }
            else
            {
                // Nodo con solo un hijo o sin hijos
                if (root.Left == null) return root.Right;
                if (root.Right == null) return root.Left;

                // Nodo con dos hijos: obtener el sucesor inorden (el más pequeño en el subárbol derecho)
                root.Value = MinValue(root.Right);

                // Eliminar el sucesor inorden
                root.Right = DeleteRec(root.Right, root.Value);
            }

            return root;
        }

        private int MinValue(Node<int> root)
        {
            int minValue = root.Value;
            while (root.Left != null)
            {
                minValue = root.Left.Value;
                root = root.Left;
            }
            return minValue;
        }

        // 8. Recorrido Inorden
        public List<int> InOrderTraversal()
        {
            var result = new List<int>();
            InOrderTraversalRec(Root, result);
            return result;
        }

        private void InOrderTraversalRec(Node<int>? root, List<int> result)
        {
            if (root != null)
            {
                InOrderTraversalRec(root.Left, result);
                result.Add(root.Value);
                InOrderTraversalRec(root.Right, result);
            }
        }

        // 6. Recorrido Preorden
        public List<int> PreOrderTraversal()
        {
            var result = new List<int>();
            PreOrderTraversalRec(Root, result);
            return result;
        }

        private void PreOrderTraversalRec(Node<int>? root, List<int> result)
        {
            if (root != null)
            {
                result.Add(root.Value);
                PreOrderTraversalRec(root.Left, result);
                PreOrderTraversalRec(root.Right, result);
            }
        }

        // 7. Recorrido Postorden
        public List<int> PostOrderTraversal()
        {
            var result = new List<int>();
            PostOrderTraversalRec(Root, result);
            return result;
        }

        private void PostOrderTraversalRec(Node<int>? root, List<int> result)
        {
            if (root != null)
            {
                PostOrderTraversalRec(root.Left, result);
                PostOrderTraversalRec(root.Right, result);
                result.Add(root.Value);
            }
        }

        // 5. Recorrido por Amplitud (BFS)
        public List<int> BreadthFirstTraversal()
        {
            var result = new List<int>();
            if (Root == null) return result;

            var queue = new Queue<Node<int>>();
            queue.Enqueue(Root);

            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                result.Add(node.Value);

                if (node.Left != null) queue.Enqueue(node.Left);
                if (node.Right != null) queue.Enqueue(node.Right);
            }

            return result;
        }

        // 9. Número de Niveles (Altura)
        public int GetHeight()
        {
            return GetHeightRec(Root);
        }

        private int GetHeightRec(Node<int>? root)
        {
            if (root == null) return 0;
            int leftHeight = GetHeightRec(root.Left);
            int rightHeight = GetHeightRec(root.Right);
            return Math.Max(leftHeight, rightHeight) + 1;
        }

        // 10. Nivel de un Nodo
        public int GetNodeLevel(int value)
        {
            return GetNodeLevelRec(Root, value, 1);
        }

        private int GetNodeLevelRec(Node<int>? root, int value, int level)
        {
            if (root == null) return -1;
            if (root.Value == value) return level;

            int downlevel = GetNodeLevelRec(root.Left, value, level + 1);
            if (downlevel != -1) return downlevel;

            downlevel = GetNodeLevelRec(root.Right, value, level + 1);
            return downlevel;
        }

        // 11. Contar Nodos
        public int CountNodes()
        {
            return CountNodesRec(Root);
        }

        private int CountNodesRec(Node<int>? root)
        {
            if (root == null) return 0;
            return 1 + CountNodesRec(root.Left) + CountNodesRec(root.Right);
        }

        // 12. Encontrar Máximo
        public int? FindMaximum()
        {
            if (Root == null) return null;
            var current = Root;
            while (current.Right != null)
            {
                current = current.Right;
            }
            return current.Value;
        }
    }
}
