
using System;
using System.Collections.Generic;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Combat
{
    public static class CombatSequenceGenerator
    {
        private static readonly QTEDirection[] Directions =
        {
            QTEDirection.Up,
            QTEDirection.Down,
            QTEDirection.Left,
            QTEDirection.Right
        };

        public static QTEDirection[] Generate(
            int challengeCount,
            int maximumConsecutive,
            int? seed = null)
        {
            challengeCount = Math.Max(1, challengeCount);

            maximumConsecutive =
                Math.Max(1, maximumConsecutive);

            Random random = seed.HasValue
                ? new Random(seed.Value)
                : new Random(Guid.NewGuid().GetHashCode());

            QTEDirection[] sequence =
                new QTEDirection[challengeCount];

            List<QTEDirection> bag =
                new List<QTEDirection>();

            int consecutiveCount = 0;

            for (int i = 0; i < challengeCount; i++)
            {
                if (bag.Count == 0)
                {
                    bag.AddRange(Directions);
                }

                List<QTEDirection> candidates =
                    new List<QTEDirection>();

                foreach (QTEDirection direction in bag)
                {
                    bool exceedsLimit =
                        i > 0 &&
                        direction == sequence[i - 1] &&
                        consecutiveCount >=
                            maximumConsecutive;

                    if (!exceedsLimit)
                    {
                        candidates.Add(direction);
                    }
                }

                // If the remaining bag contains only a
                // prohibited repeat, refill the bag.
                if (candidates.Count == 0)
                {
                    bag.Clear();
                    bag.AddRange(Directions);

                    foreach (QTEDirection direction in bag)
                    {
                        if (i == 0 ||
                            direction != sequence[i - 1])
                        {
                            candidates.Add(direction);
                        }
                    }
                }

                QTEDirection selected =
                    candidates[random.Next(candidates.Count)];

                sequence[i] = selected;

                bag.Remove(selected);

                if (i > 0 &&
                    selected == sequence[i - 1])
                {
                    consecutiveCount++;
                }
                else
                {
                    consecutiveCount = 1;
                }
            }

            return sequence;
        }
    }
}
