using Prism.Events;
using Yi.Abp.Domain.Shared.Dtos;

namespace NetLab.Wpf.Core.Events;

public class UserLoggedInEvent : PubSubEvent<LoginUser>
{ }

public class UserLoggedOutEvent : PubSubEvent<LoginUser>
{ }

public class UserInfoUpdatedEvent : PubSubEvent<LoginUser>
{ }
