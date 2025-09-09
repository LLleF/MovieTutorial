namespace MovieTutorial;

public interface IMultiTenantRow
{
    Int32Field TenantIdField { get; }
}