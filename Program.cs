using System;
using System.Collections;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Runtime.Versioning;
using System.Windows.Markup;

// Add this to ignore the warning of CA1416(OS Error)
[SupportedOSPlatform("windows")]
public class App
{

    // setting "PerformanceCounter" as static so that it can be used in other static methods
    // "?" makes PerformanceCounter as nullable, which allows avgcounter64Sample and Base to benull
    private static PerformanceCounter? avgCounter64Sample;
    private static PerformanceCounter? avgCounter64SampleBase;

    public static void Main()
    {
        // Create an array list that will store samples
        ArrayList samplesList = new ArrayList();

        if (SetupCategory())
        {
            return;
        }
        CreateCounters();
        CollectSamples(samplesList);
        CalculateResults(samplesList);
    }

    private static bool SetupCategory()
    {
        /*
            PerformanceCounterCategory.Exists(string categoryName);
                - Determines whether the category is registered on the local computer
                - Returns true if the category is registered.
        */
        // if PerformanceCounterCategory doesn't exists create the "CounterCreationDataCollection"
        if (!PerformanceCounterCategory.Exists("AverageCounter64SampleCategory"))
        {
            // CounterCreationDataCollection object
            CounterCreationDataCollection counterDataCollection = new CounterCreationDataCollection();

            // Counter
            CounterCreationData averageCount64 = new CounterCreationData();         // CounterCreationData: "Defines the counter type, name, and Help string for a custom counter"
            /*
                AverageCount64
                    - average counter that shows how many items are processed, on average, during an operation.
                    - ratio: (items processed/number of operation)
                    - value: 0x40020500 (like syscall value)
            */
            averageCount64.CounterType = PerformanceCounterType.AverageCount64;     // sets the performance counter type of custom counter
            averageCount64.CounterName = "AverageCounter64Sample";                  // sets the name of the custom counter
            counterDataCollection.Add(averageCount64);                              // Adds an instance of the "CounterCreationData" class to the collection

            // base Counter
            CounterCreationData averageCount64Base = new CounterCreationData();
            /*
                AverageBase
                    - A base counter that is used in the calculation of time or count averages. 
                    - value: 0x40000200 (like syscall value)
            */
            averageCount64Base.CounterType = PerformanceCounterType.AverageBase;
            averageCount64Base.CounterName = "AverageCounter64SampleBase";
            counterDataCollection.Add(averageCount64Base);

            // Create the category
            /*
                PerformanceCounterCategory.Create(string categoryName, string categoryHelp, System.Diagnosits.CounterCreationDataCollection counterData);
                    - categoryName: Name of the custom performance counter category
                    - categoryHelp: A description of the custom category
                    - counterData: CounterCreationDataCollection that specifies the counters to create as part of the new category
            */
            PerformanceCounterCategory.Create("AverageCounter64SampleCategory",
                "Demonstrates usage of the AverageCounter64 performance counter type.",
                PerformanceCounterCategoryType.SingleInstance, counterDataCollection);

            return (true);
        }
        else
        {
            Console.WriteLine("Category exists - AverageCounter64SampleCategory");
            return (false);
        }
    }

    /*
        PerformanceCounter(string categoryName, string counterName, boolean readOnly);
            - categoryName: Name the performance counter category
            - counterName: Name of the performance counter
            - readOnly: make it "false" to access the counter in read/write mode.
    */
    private static void CreateCounters()
    {
        // Create the counters
        avgCounter64Sample = new PerformanceCounter("AverageCounter64SampleCategory",
            "AverageCounter64Sample",
            false);

        avgCounter64SampleBase = new PerformanceCounter("AverageCounter64SampleCategory",
            "AverageCounter64SampleBase",
            false);

        avgCounter64Sample.RawValue = 0;
        avgCounter64SampleBase.RawValue = 0;
    }

    private static void CollectSamples(ArrayList samplesList)
    {
        // Create a randum number with a seed
        Random r = new Random(DateTime.Now.Millisecond);

        // Loop for the samples
        for (int i = 0; i < 100; i++)
        {
            // get a random number 1 through 9
            int value = r.Next(1, 10);
            Console.Write(i + " = " + value);

            avgCounter64Sample.IncrementBy(value);
            avgCounter64SampleBase.Increment();

            // for every 10th iteration save data to the ArrayList
            if ((i % 10) == 9)
            {
                OutputSample(avgCounter64Sample.NextSample());
                samplesList.Add(avgCounter64Sample.NextSample());
            }
            else
            {
                Console.WriteLine();
            }
            System.Threading.Thread.Sleep(50);
        }
    }

    private static void CalculateResults(ArrayList samplesList)
    {
        for (int i = 0; i < (samplesList.Count - 1); i++)
        {
            // output the sample.
            OutputSample((CounterSample)samplesList[i]);
            OutputSample((CounterSample)samplesList[i + 1]);

            // Use .NET to calculate the counter value.
            Console.WriteLine(".NET computed counter value = " +
                CounterSampleCalculator.ComputeCounterValue((CounterSample)samplesList[i]),
                (CounterSample)samplesList[i + 1]);


            // Calculate the counter value manually.
            Console.WriteLine("My computed counter value = " +
                MyComputeCounterValue((CounterSample)samplesList[i],
                (CounterSample)samplesList[i + 1]));
        }
    }

    private static Single MyComputeCounterValue(CounterSample s0, CounterSample s1)
    {
        Single numerator = (Single)s1.RawValue - (Single)s0.RawValue;
        Single denomenator = (Single)s1.BaseValue - (Single)s0.BaseValue;
        Single counterValue = numerator / denomenator;
        return (counterValue);

    }
    // Output information about the counter sample.
    private static void OutputSample(CounterSample s)
    {
        Console.WriteLine("\r\n+++++++++++");
        Console.WriteLine("Sample values - \r\n");
        Console.WriteLine("   BaseValue        = " + s.BaseValue);
        Console.WriteLine("   CounterFrequency = " + s.CounterFrequency);
        Console.WriteLine("   CounterTimeStamp = " + s.CounterTimeStamp);
        Console.WriteLine("   CounterType      = " + s.CounterType);
        Console.WriteLine("   RawValue         = " + s.RawValue);
        Console.WriteLine("   SystemFrequency  = " + s.SystemFrequency);
        Console.WriteLine("   TimeStamp        = " + s.TimeStamp);
        Console.WriteLine("   TimeStamp100nSec = " + s.TimeStamp100nSec);
        Console.WriteLine("++++++++++++++++++++++");
    }
}