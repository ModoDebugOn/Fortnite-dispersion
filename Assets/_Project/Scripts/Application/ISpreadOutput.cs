using System.Collections.Generic;

namespace Spread.Application
{
    public interface ISpreadOutput
    {
        void ShotFired(ShotData shot);

        /// <summary>Many bullets at once, to see the shape they draw.</summary>
        void CloudFired(IReadOnlyList<ShotData> shots);

        void Cleared();

        void Show(SpreadState state);
    }
}
