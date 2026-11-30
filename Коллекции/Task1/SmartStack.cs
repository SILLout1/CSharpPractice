using System.Collections;

namespace CSharpPractice.Collections.Task1;

/// <summary>
/// Представляет стек с динамической ёмкостью.
/// </summary>
/// <typeparam name="T">Тип элементов стека.</typeparam>
internal class SmartStack<T> : IEnumerable<T>
{
	/// <summary>
	/// Начальная ёмкость стека.
	/// </summary>
	private const int DefaultCapacity = 4;

	/// <summary>
	/// Массив элементов стека.
	/// </summary>
	private T[] _items;

	/// <summary>
	/// Количество элементов в стеке.
	/// </summary>
	public int Count { get; private set; }

	/// <summary>
	/// Ёмкость внутреннего массива.
	/// </summary>
	public int Capacity => _items.Length;

	/// <summary>
	/// Создаёт стек с начальной ёмкостью.
	/// </summary>
	public SmartStack() : this(DefaultCapacity)
	{
	}

	/// <summary>
	/// Создаёт стек с указанной ёмкостью.
	/// </summary>
	/// <param name="capacity">Начальная ёмкость.</param>
	public SmartStack(int capacity)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(capacity);

		_items = new T[capacity];
	}

	/// <summary>
	/// Создаёт стек из последовательности элементов.
	/// </summary>
	/// <param name="items">Последовательность элементов.</param>
	public SmartStack(IEnumerable<T> items) : this()
	{
		PushRange(items);

		Array.Resize(ref _items, Count);
	}

	/// <summary>
	/// Предоставляет доступ к элементу по глубине.
	/// </summary>
	/// <param name="depth">Глубина элемента.</param>
	public T this[int depth]
	{
		get
		{
			return _items[GetIndex(depth)];
		}
		set
		{
			_items[GetIndex(depth)] = value;
		}
	}

	/// <summary>
	/// Добавляет элемент на вершину стека.
	/// </summary>
	/// <param name="item">Добавляемый элемент.</param>
	public void Push(T item)
	{
		if (Count == Capacity)
		{
			int newCapacity = Capacity == 0
				? 1
				: Capacity * 2;

			Array.Resize(ref _items, newCapacity);
		}

		_items[Count] = item;
		Count++;
	}

	/// <summary>
	/// Добавляет последовательность элементов в стек.
	/// </summary>
	/// <param name="items">Добавляемые элементы.</param>
	public void PushRange(IEnumerable<T> items)
	{
		ArgumentNullException.ThrowIfNull(items);

		foreach (T item in items)
		{
			Push(item);
		}
	}

	/// <summary>
	/// Удаляет и возвращает верхний элемент стека.
	/// </summary>
	/// <returns>Верхний элемент стека.</returns>
	public T Pop()
	{
		T item = Peek();

		Count--;
		_items[Count] = default!;

		return item;
	}

	/// <summary>
	/// Возвращает верхний элемент без удаления.
	/// </summary>
	/// <returns>Верхний элемент стека.</returns>
	public T Peek()
	{
		if (Count == 0)
		{
			throw new InvalidOperationException("Стек пуст.");
		}

		return _items[Count - 1];
	}

	/// <summary>
	/// Проверяет наличие элемента в стеке.
	/// </summary>
	/// <param name="item">Искомый элемент.</param>
	/// <returns>Результат проверки наличия элемента.</returns>
	public bool Contains(T item)
	{
		return Array.IndexOf(_items, item, 0, Count) >= 0;
	}

	/// <summary>
	/// Перечисляет элементы от вершины к основанию.
	/// </summary>
	/// <returns>Перечислитель элементов стека.</returns>
	public IEnumerator<T> GetEnumerator()
	{
		for (var index = Count - 1; index >= 0; index--)
		{
			yield return _items[index];
		}
	}

	/// <summary>
	/// Возвращает необобщённый перечислитель.
	/// </summary>
	/// <returns>Перечислитель элементов стека.</returns>
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	/// <summary>
	/// Преобразует глубину элемента в индекс массива.
	/// </summary>
	/// <param name="depth">Глубина элемента.</param>
	/// <returns>Индекс элемента массива.</returns>
	private int GetIndex(int depth)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(depth);
		ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(
			depth, Count);

		return Count - 1 - depth;
	}
}