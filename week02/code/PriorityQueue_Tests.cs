using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Insertar elementos donde el objeto con mayor prioridad está al final de la cola: ItemA (Pri: 2), ItemB (Pri: 3), ItemC (Pri: 5).
    // Expected Result: Debe retornar ItemC debido a que posee la prioridad más alta.
    // Defect(s) Found: El ciclo for utilizaba la condición `index < _queue.Count - 1`, ignorando el último elemento de la lista. Esto hacía que ItemC fuera ignorado e ItemB fuera devuelto por error.
    public void TestPriorityQueue_1()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("ItemA", 2);
        priorityQueue.Enqueue("ItemB", 3);
        priorityQueue.Enqueue("ItemC", 5);

        var result = priorityQueue.Dequeue();
        Assert.AreEqual("ItemC", result);
    }

    [TestMethod]
    // Scenario: Insertar múltiples elementos con la misma prioridad máxima para evaluar la regla FIFO: ItemA (Pri: 5), ItemB (Pri: 2), ItemC (Pri: 5).
    // Expected Result: Debe retornar ItemA primero porque llegó antes que ItemC a la cola.
    // Defect(s) Found: La condición original utilizaba `>=` en lugar de `>`, lo cual causaba que el elemento más reciente reemplazara al más antiguo con la misma prioridad máxima, violando el principio FIFO.
    public void TestPriorityQueue_2()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("ItemA", 5);
        priorityQueue.Enqueue("ItemB", 2);
        priorityQueue.Enqueue("ItemC", 5);

        var result = priorityQueue.Dequeue();
        Assert.AreEqual("ItemA", result);
    }

    [TestMethod]
    // Scenario: Insertar varios elementos y realizar llamadas consecutivas a Dequeue para comprobar que los elementos son realmente eliminados.
    // Expected Result: El primer Dequeue debe retornar ItemA (Pri: 4), el segundo Dequeue debe retornar ItemB (Pri: 1).
    // Defect(s) Found: El método Dequeue no incluía la instrucción `_queue.RemoveAt()`. Como resultado, los elementos nunca salían de la cola y las llamadas sucesivas retornaban siempre el mismo valor.
    public void TestPriorityQueue_3()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("ItemA", 4);
        priorityQueue.Enqueue("ItemB", 1);

        var firstResult = priorityQueue.Dequeue();
        var secondResult = priorityQueue.Dequeue();

        Assert.AreEqual("ItemA", firstResult);
        Assert.AreEqual("ItemB", secondResult);
    }

    [TestMethod]
    // Scenario: Intentar realizar un Dequeue sobre una cola de prioridad vacía.
    // Expected Result: Se debe lanzar una InvalidOperationException con el mensaje exacto "The queue is empty."
    // Defect(s) Found: Ninguno. La validación inicial de la cola funcionaba correctamente lanzando la excepción esperada.
    public void TestPriorityQueue_Empty()
    {
        var priorityQueue = new PriorityQueue();

        try
        {
            priorityQueue.Dequeue();
            Assert.Fail("Exception should have been thrown.");
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message);
        }
        catch (AssertFailedException)
        {
            throw;
        }
        catch (Exception e)
        {
            Assert.Fail($"Unexpected exception of type {e.GetType()} caught: {e.Message}");
        }
    }
}