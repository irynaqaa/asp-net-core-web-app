using System;
using System.Collections.Generic;
using Moq;
using ServiceStack;
using ServiceStack.Auth;
using ServiceStack.Web;
using Xunit;

namespace Tests.Unit
{
    public class AuditAuthEventsTests : IDisposable
    {
        private readonly Mock<IAppHost> _mockAppHost;
        private readonly Mock<IAuthRepository> _mockRepo;
        private readonly Mock<IRequest> _mockRequest;
        private readonly Mock<IAuthSession> _mockSession;
        private readonly AuditAuthEvents _auditEvents;
        private readonly DateTime _testStartUtc;

        public AuditAuthEventsTests()
        {
            _mockAppHost = new Mock<IAppHost>();
            _mockRepo = new Mock<IAuthRepository>();
            _mockRequest = new Mock<IRequest>();
            _mockSession = new Mock<IAuthSession>();
            _auditEvents = new AuditAuthEvents();

            HostContext.AppHost = _mockAppHost.Object;
            _testStartUtc = DateTime.UtcNow;
        }

        public void Dispose()
        {
            HostContext.AppHost = null;
        }

        [Fact]
        public void HappyPath_ShouldUpdateAllAuditFields()
        {
            var customUser = new CustomUser { Id = 1, DisplayName = "TestUser", Email = "test@example.com" };
            var profileUrl = "http://example.com/profile/1";
            var clientIp = "192.168.1.100";

            _mockAppHost.Setup(x => x.TryResolve<IAuthRepository>(out It.Ref<IAuthRepository>.IsAny))
                .Callback(new TryResolveCallback<IAuthRepository>((out IAuthRepository repo) => repo = _mockRepo.Object))
                .Returns(true);

            _mockSession.Setup(s => s.GetUserAuth()).Returns(customUser);
            _mockSession.Setup(s => s.Meta).Returns(new Dictionary<string, string> { { "ProfileUrl", profileUrl } });
            _mockRequest.Setup(r => r.GetClientIpAddress()).Returns(clientIp);

            _auditEvents.OnAuthenticated(_mockRequest.Object, _mockSession.Object);

            Assert.Equal(clientIp, customUser.LastLoginIp);
            Assert.Equal(profileUrl, customUser.ProfileUrl);
            Assert.InRange(customUser.LastLoginDateUtc.Value, _testStartUtc.AddSeconds(-2), DateTime.UtcNow.AddSeconds(2));

            _mockRepo.Verify(r => r.SaveUserAuth(customUser), Times.Once);
            _mockRepo.Verify(r => r.Dispose(), Times.Once);
        }

        [Fact]
        public void MissingRepository_ShouldExitSilently()
        {
            var customUser = new CustomUser();

            _mockAppHost.Setup(x => x.TryResolve<IAuthRepository>(out It.Ref<IAuthRepository>.IsAny))
                .Callback(new TryResolveCallback<IAuthRepository>((out IAuthRepository repo) => repo = null))
                .Returns(false);

            _mockSession.Setup(s => s.GetUserAuth()).Returns(customUser);
            _mockRequest.Setup(r => r.GetClientIpAddress()).Returns("10.0.0.1");

            var exception = Record.Exception(() => _auditEvents.OnAuthenticated(_mockRequest.Object, _mockSession.Object));
            Assert.Null(exception);
            _mockRepo.Verify(r => r.SaveUserAuth(It.IsAny<UserAuth>()), Times.Never);
        }

        [Fact]
        public void WrongUserType_ShouldExitSilently()
        {
            var baseUser = new UserAuth();

            _mockAppHost.Setup(x => x.TryResolve<IAuthRepository>(out It.Ref<IAuthRepository>.IsAny))
                .Callback(new TryResolveCallback<IAuthRepository>((out IAuthRepository repo) => repo = _mockRepo.Object))
                .Returns(true);

            _mockSession.Setup(s => s.GetUserAuth()).Returns(baseUser);
            _mockRequest.Setup(r => r.GetClientIpAddress()).Returns("10.0.0.2");

            var exception = Record.Exception(() => _auditEvents.OnAuthenticated(_mockRequest.Object, _mockSession.Object));
            Assert.Null(exception);
            _mockRepo.Verify(r => r.SaveUserAuth(It.IsAny<UserAuth>()), Times.Never);
        }

        [Fact]
        public void AbsentProfileUrl_ShouldSetNull()
        {
            var customUser = new CustomUser();
            var clientIp = "127.0.0.1";

            _mockAppHost.Setup(x => x.TryResolve<IAuthRepository>(out It.Ref<IAuthRepository>.IsAny))
                .Callback(new TryResolveCallback<IAuthRepository>((out IAuthRepository repo) => repo = _mockRepo.Object))
                .Returns(true);

            _mockSession.Setup(s => s.GetUserAuth()).Returns(customUser);
            _mockSession.Setup(s => s.Meta).Returns(new Dictionary<string, string>());
            _mockRequest.Setup(r => r.GetClientIpAddress()).Returns(clientIp);

            _auditEvents.OnAuthenticated(_mockRequest.Object, _mockSession.Object);

            Assert.Null(customUser.ProfileUrl);
            Assert.Equal(clientIp, customUser.LastLoginIp);
            _mockRepo.Verify(r => r.SaveUserAuth(customUser), Times.Once);
        }

        [Fact]
        public void IpExtraction_ShouldUseRequestExtension()
        {
            var customUser = new CustomUser();
            var clientIp = "203.0.113.5";

            _mockAppHost.Setup(x => x.TryResolve<IAuthRepository>(out It.Ref<IAuthRepository>.IsAny))
                .Callback(new TryResolveCallback<IAuthRepository>((out IAuthRepository repo) => repo = _mockRepo.Object))
                .Returns(true);

            _mockSession.Setup(s => s.GetUserAuth()).Returns(customUser);
            _mockSession.Setup(s => s.Meta).Returns(new Dictionary<string, string>());
            _mockRequest.Setup(r => r.GetClientIpAddress()).Returns(clientIp);

            _auditEvents.OnAuthenticated(_mockRequest.Object, _mockSession.Object);

            Assert.Equal(clientIp, customUser.LastLoginIp);
            _mockRepo.Verify(r => r.SaveUserAuth(customUser), Times.Once);
        }

        [Fact]
        public void Timestamp_ShouldBeUtcNow()
        {
            var customUser = new CustomUser();
            var clientIp = "10.10.10.10";

            _mockAppHost.Setup(x => x.TryResolve<IAuthRepository>(out It.Ref<IAuthRepository>.IsAny))
                .Callback(new TryResolveCallback<IAuthRepository>((out IAuthRepository repo) => repo = _mockRepo.Object))
                .Returns(true);

            _mockSession.Setup(s => s.GetUserAuth()).Returns(customUser);
            _mockSession.Setup(s => s.Meta).Returns(new Dictionary<string, string>());
            _mockRequest.Setup(r => r.GetClientIpAddress()).Returns(clientIp);

            var before = DateTime.UtcNow;
            _auditEvents.OnAuthenticated(_mockRequest.Object, _mockSession.Object);
            var after = DateTime.UtcNow;

            Assert.NotNull(customUser.LastLoginDateUtc);
            Assert.InRange(customUser.LastLoginDateUtc.Value, before.AddSeconds(-2), after.AddSeconds(2));
        }

        [Fact]
        public void DisposeCalledExactlyOnce()
        {
            var customUser = new CustomUser();
            var clientIp = "8.8.8.8";

            _mockAppHost.Setup(x => x.TryResolve<IAuthRepository>(out It.Ref<IAuthRepository>.IsAny))
                .Callback(new TryResolveCallback<IAuthRepository>((out IAuthRepository repo) => repo = _mockRepo.Object))
                .Returns(true);

            _mockSession.Setup(s => s.GetUserAuth()).Returns(customUser);
            _mockSession.Setup(s => s.Meta).Returns(new Dictionary<string, string>());
            _mockRequest.Setup(r => r.GetClientIpAddress()).Returns(clientIp);

            _auditEvents.OnAuthenticated(_mockRequest.Object, _mockSession.Object);

            _mockRepo.Verify(r => r.Dispose(), Times.Once);
        }

        [Fact]
        public void NoSideEffects_ShouldNotModifyOtherFields()
        {
            var customUser = new CustomUser
            {
                Id = 42,
                DisplayName = "OriginalName",
                Email = "original@example.com",
                FirstName = "OriginalFirst",
                LastName = "OriginalLast"
            };
            var originalDisplayName = customUser.DisplayName;
            var originalEmail = customUser.Email;
            var originalFirstName = customUser.FirstName;
            var originalLastName = customUser.LastName;

            var clientIp = "1.2.3.4";
            var profileUrl = "http://example.com/profile/42";

            _mockAppHost.Setup(x => x.TryResolve<IAuthRepository>(out It.Ref<IAuthRepository>.IsAny))
                .Callback(new TryResolveCallback<IAuthRepository>((out IAuthRepository repo) => repo = _mockRepo.Object))
                .Returns(true);

            _mockSession.Setup(s => s.GetUserAuth()).Returns(customUser);
            _mockSession.Setup(s => s.Meta).Returns(new Dictionary<string, string> { { "ProfileUrl", profileUrl } });
            _mockRequest.Setup(r => r.GetClientIpAddress()).Returns(clientIp);

            _auditEvents.OnAuthenticated(_mockRequest.Object, _mockSession.Object);

            Assert.Equal(originalDisplayName, customUser.DisplayName);
            Assert.Equal(originalEmail, customUser.Email);
            Assert.Equal(originalFirstName, customUser.FirstName);
            Assert.Equal(originalLastName, customUser.LastName);
            Assert.Equal(profileUrl, customUser.ProfileUrl);
            Assert.Equal(clientIp, customUser.LastLoginIp);
            Assert.NotNull(customUser.LastLoginDateUtc);
        }

        private delegate bool TryResolveCallback<T>(out T service);
    }

    public class CustomUser : UserAuth
    {
        public string ProfileUrl { get; set; }
        public string LastLoginIp { get; set; }
        public DateTime? LastLoginDateUtc { get; set; }
    }

    public class AuditAuthEvents
    {
        public void OnAuthenticated(IRequest request, IAuthSession session)
        {
            if (!HostContext.AppHost.TryResolve<IAuthRepository>(out var repo) || repo == null)
                return;

            var userAuth = session.GetUserAuth() as CustomUser;
            if (userAuth == null)
                return;

            userAuth.LastLoginIp = request.GetClientIpAddress();
            userAuth.LastLoginDateUtc = DateTime.UtcNow;

            if (session.Meta != null && session.Meta.TryGetValue("ProfileUrl", out var profileUrl))
                userAuth.ProfileUrl = profileUrl;
            else
                userAuth.ProfileUrl = null;

            repo.SaveUserAuth(userAuth);
            repo.Dispose();
        }
    }
}