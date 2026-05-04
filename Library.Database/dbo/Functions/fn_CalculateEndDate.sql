create function fn_CalculateEndDate (
    @StartDate date,
    @DurationType tinyint
)
returns date
as
begin
    return
        case @DurationType
            when 1 then dateadd(month, 1, @StartDate)
            when 2 then dateadd(month, 3, @StartDate)
            when 3 then dateadd(month, 6, @StartDate)
            when 4 then dateadd(year, 1, @StartDate)
            else null
        end
end