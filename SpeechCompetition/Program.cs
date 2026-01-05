namespace SpeechCompetition
{
    public class Program
    {
        static int participantsCount = 0;

        static void Main(string[] args)
        {
            for (int i = 1; i<=10; i++)
            {
                Thread t = new Thread(EnterSpeechCompetition);
                t.Start();
            }
        }

        static void EnterSpeechCompetition(object participantId)
        {
            Monitor.Enter(typeof(Program));


            try
            {
                participantsCount++;
                Console.WriteLine($"Participant {participantId} entered. Total participants: {participantsCount}");
            }
            finally
            {
                Monitor.Exit(typeof(Program));
            }
            Thread.Sleep(1000); // Simulate time taken for speech

            Monitor.Enter(typeof(Program));
        }
    }
}
