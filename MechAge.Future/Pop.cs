using MechAge.Future.PopJobs;

namespace MechAge.Future;

public sealed class Pop
{
    private IPopJob? _job;

    public const double FoodConsumptionCubicMetersPerDay = 0.2;
    public const double ConsumerGoodsConsumptionPerDay = 0.1;
    public const double WaterConsumptionCubicMetersPerDay = 0.3;
    public const double IdealGrowthPerDay = 0.2;

    public double Health { get; set; }
    public double Happiness { get; set; }

    public IPopJob? Job
    {
        get => _job;
        set
        {
            if (ReferenceEquals(_job, value))
            {
                return;
            }

            if (value is not null
                && value.AssignedPop is not null
                && !ReferenceEquals(value.AssignedPop, this))
            {
                throw new InvalidOperationException("This job is already assigned to another Pop.");
            }

            if (_job is not null)
            {
                _job.AssignedPop = null;
            }

            _job = value;
            if (value is not null)
            {
                value.AssignedPop = this;
            }
        }
    }
}
