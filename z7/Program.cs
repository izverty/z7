using System;
using System.Collections.Generic;
using System.IO;
public delegate int PriorityQueueComparer<T>(T x, T y);

public class MyPriorityQueue<T>
{
    private T[] queue;
    private int size;
    private PriorityQueueComparer<T> comparator;
    public MyPriorityQueue()
    {
        queue = new T[11];
        size = 0;
        comparator = DefaultComparer;
    }
    public MyPriorityQueue(T[] a)
    {
        if (a == null) throw new ArgumentNullException("Массив не может быть null");

        queue = new T[a.Length];
        size = a.Length;
        comparator = DefaultComparer;

        Array.Copy(a, queue, a.Length);
        BuildHeap();
    }
    public MyPriorityQueue(int initialCapacity)
    {
        if (initialCapacity < 1) throw new ArgumentException("Ёмкость должна быть положительной");

        queue = new T[initialCapacity];
        size = 0;
        comparator = DefaultComparer;
    }
    public MyPriorityQueue(int initialCapacity, PriorityQueueComparer<T> comparer)
    {
        if (initialCapacity < 1) throw new ArgumentException("Ёмкость должна быть положительной");

        queue = new T[initialCapacity];
        size = 0;
        comparator = comparer ?? DefaultComparer;
    }
    public MyPriorityQueue(MyPriorityQueue<T> other)
    {
        if (other == null) throw new ArgumentNullException("Очередь не может быть null");

        queue = new T[other.queue.Length];
        size = other.size;
        comparator = other.comparator;

        Array.Copy(other.queue, queue, size);
    }
    public void Add(T e)
    {
        if (size == queue.Length)
        {
            ResizeArray();
        }

        queue[size] = e;
        size++;
        HeapifyUp(size - 1);
    }
    public void AddAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException("Массив не может быть null");

        foreach (T item in a)
        {
            Add(item);
        }
    }
    public void Clear()
    {
        Array.Clear(queue, 0, size);
        size = 0;
    }
    public bool Contains(object o)
    {
        if (o == null) return false;

        for (int i = 0; i < size; i++)
        {
            if (queue[i].Equals((T)o))
            {
                return true;
            }
        }
        return false;
    }
    public bool ContainsAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException("Массив не может быть null");

        foreach (T item in a)
        {
            if (!Contains(item))
            {
                return false;
            }
        }
        return true;
    }
    public bool IsEmpty()
    {
        return size == 0;
    }
    public bool Remove(object o)
    {
        if (o == null) return false;

        for (int i = 0; i < size; i++)
        {
            if (queue[i].Equals((T)o))
            {
                RemoveAt(i);
                return true;
            }
        }
        return false;
    }
    public bool RemoveAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException("Массив не может быть null");

        bool modified = false;
        foreach (T item in a)
        {
            if (Remove(item))
            {
                modified = true;
            }
        }
        return modified;
    }
    public bool RetainAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException("Массив не может быть null");

        bool modified = false;
        List<T> toRemove = new List<T>();
        for (int i = 0; i < size; i++)
        {
            bool found = false;
            foreach (T item in a)
            {
                if (queue[i].Equals(item))
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                toRemove.Add(queue[i]);
                modified = true;
            }
        }
        foreach (T item in toRemove)
        {
            Remove(item);
        }

        return modified;
    }
    public int Size()
    {
        return size;
    }
    public T[] ToArray()
    {
        T[] result = new T[size];
        Array.Copy(queue, result, size);
        return result;
    }
    public T[] ToArray(T[] a)
    {
        if (a == null)
        {
            return ToArray();
        }

        if (a.Length < size)
        {
            return ToArray();
        }

        Array.Copy(queue, a, size);
        if (a.Length > size)
        {
            a[size] = default(T);
        }

        return a;
    }
    public T Element()
    {
        if (size == 0) throw new InvalidOperationException("Очередь пуста");
        return queue[0];
    }
    public bool Offer(T obj)
    {
        try
        {
            Add(obj);
            return true;
        }
        catch
        {
            return false;
        }
    }
    public T Peek()
    {
        if (size == 0) return default(T);
        return queue[0];
    }
    public T Poll()
    {
        if (size == 0) return default(T);

        T result = queue[0];
        RemoveAt(0);
        return result;
    }
    private void ResizeArray()
    {
        int newCapacity;
        if (queue.Length < 64)
        {
            newCapacity = queue.Length * 2;
        }
        else
        {
            newCapacity = queue.Length + (queue.Length / 2);
        }

        T[] newQueue = new T[newCapacity];
        Array.Copy(queue, newQueue, size);
        queue = newQueue;
    }
    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            if (comparator(queue[index], queue[parentIndex]) > 0)
            {
                Swap(index, parentIndex);
                index = parentIndex;
            }
            else
            {
                break;
            }
        }
    }
    private void HeapifyDown(int index)
    {
        while (true)
        {
            int leftChild = 2 * index + 1;
            int rightChild = 2 * index + 2;
            int largest = index;

            if (leftChild < size && comparator(queue[leftChild], queue[largest]) > 0)
            {
                largest = leftChild;
            }

            if (rightChild < size && comparator(queue[rightChild], queue[largest]) > 0)
            {
                largest = rightChild;
            }

            if (largest != index)
            {
                Swap(index, largest);
                index = largest;
            }
            else
            {
                break;
            }
        }
    }
    private void BuildHeap()
    {
        for (int i = size / 2 - 1; i >= 0; i--)
        {
            HeapifyDown(i);
        }
    }
    private void RemoveAt(int index)
    {
        if (index < 0 || index >= size) return;

        queue[index] = queue[size - 1];
        size--;
        HeapifyDown(index);
    }
    private void Swap(int i, int j)
    {
        T temp = queue[i];
        queue[i] = queue[j];
        queue[j] = temp;
    }
    private int DefaultComparer(T x, T y)
    {
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        return Comparer<T>.Default.Compare(x, y);
    }


    public void Print()
    {
        Console.Write("Очередь с приоритетами: ");
        for (int i = 0; i < size; i++)
        {
            Console.Write(queue[i] + " ");
        }
        Console.WriteLine();
    }
}
public class Request
{
    public int Priority { get; set; }
    public int RequestNumber { get; set; }
    public int StepAdded { get; set; }
    public int StepRemoved { get; set; }

    public Request(int priority, int requestNumber, int stepAdded)
    {
        Priority = priority;
        RequestNumber = requestNumber;
        StepAdded = stepAdded;
        StepRemoved = -1;
    }

    public int WaitTime => StepRemoved - StepAdded;

    public override string ToString()
    {
        return $"Заявка №{RequestNumber}: приоритет={Priority}, добавлена на шаге={StepAdded}, " +
               $"удалена на шаге={StepRemoved}, время ожидания={WaitTime}";
    }
}

public class Program
{
    private static Random random = new Random();
    private static StreamWriter logFile;
    private static int totalRequests = 0;
    private static Request maxWaitRequest = null;
    private static int RequestComparer(Request x, Request y)
    {
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;
        if (x.Priority != y.Priority)
        {
            return y.Priority.CompareTo(x.Priority);
        }
        return x.StepAdded.CompareTo(y.StepAdded);
    }

    static void Main()
    {
        Console.Write("Введите количество шагов добавления заявок (N): ");
        int N = int.Parse(Console.ReadLine());
        logFile = new StreamWriter("log.txt");
        MyPriorityQueue<Request> queue = new MyPriorityQueue<Request>(11, RequestComparer);
        for (int step = 1; step <= N; step++)
        {
            ProcessStep(queue, step, true);
        }
        int stepCounter = N + 1;
        while (!queue.IsEmpty())
        {
            ProcessStep(queue, stepCounter, false);
            stepCounter++;
        }
        logFile.Close();
        Console.WriteLine("\n=== РЕЗУЛЬТАТЫ ===");
        Console.WriteLine($"Всего обработано заявок: {totalRequests}");
        if (maxWaitRequest != null)
        {
            Console.WriteLine($"\nЗаявка с максимальным временем ожидания:");
            Console.WriteLine(maxWaitRequest.ToString());
            Console.WriteLine($"Максимальное время ожидания: {maxWaitRequest.WaitTime} шагов");
        }

        Console.WriteLine("\nДанные сохранены в файл log.txt");
        Console.WriteLine("\nСодержимое файла log.txt:");
        string[] logs = File.ReadAllLines("log.txt");
        foreach (string log in logs)
        {
            Console.WriteLine(log);
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    static void ProcessStep(MyPriorityQueue<Request> queue, int step, bool generateRequests)
    {
        if (generateRequests)
        {
            int requestsToGenerate = random.Next(1, 11);

            for (int i = 0; i < requestsToGenerate; i++)
            {
                totalRequests++;
                int priority = random.Next(1, 6);
                Request request = new Request(priority, totalRequests, step);

                queue.Add(request);
                string logEntry = $"ADD {request.RequestNumber} {request.Priority} {step}";
                logFile.WriteLine(logEntry);
                Console.WriteLine($"Шаг {step}: {logEntry}");
            }
        }
        if (!queue.IsEmpty())
        {
            Request removedRequest = queue.Poll();
            removedRequest.StepRemoved = step;

            if (maxWaitRequest == null || removedRequest.WaitTime > maxWaitRequest.WaitTime)
            {
                maxWaitRequest = removedRequest;
            }

            string logEntry = $"REMOVE {removedRequest.RequestNumber} {removedRequest.Priority} {step}";
            logFile.WriteLine(logEntry);
            Console.WriteLine($"Шаг {step}: {logEntry}");
        }
        else if (!generateRequests)
        {
            Console.WriteLine($"Шаг {step}: Очередь пуста");
        }
    }
}
