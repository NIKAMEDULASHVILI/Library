create view vw_SubscriptionDetails
as
select s.SubscriptionID, s.CustomerID, s.DurationType, s.StartDate, 
	   s.EndDate, s.Price, s.IsActive, s.CreateDate, s.UpdateDate
from Subscriptions s
where s.IsActive = 1