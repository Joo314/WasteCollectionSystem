using Moq;
using FluentAssertions;
using MockQueryable;
using WasteCollection.BLL.Services;
using WasteCollection.Domain.DTOs;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Repositories;

namespace WasteCollection.Tests
{
    public class RequestServiceTest
    {
        private readonly Mock<IGenericRepository<WastePickupRequest>> _mockrequestRepository;
        private readonly Mock<IGenericRepository<WasteType>> _mockwasteTypeRepository;
        private readonly Mock<IGenericRepository<PricingRule>> _mockpricingRuleRepository;
        private readonly RequestService _sut;

        public RequestServiceTest()
        {
            _mockrequestRepository = new Mock<IGenericRepository<WastePickupRequest>>();
            _mockwasteTypeRepository = new Mock<IGenericRepository<WasteType>>();
            _mockpricingRuleRepository = new Mock<IGenericRepository<PricingRule>>();
            _sut = new RequestService(_mockrequestRepository.Object, _mockwasteTypeRepository.Object, _mockpricingRuleRepository.Object);
        }

        [Fact]
        public async Task GetWasteTypesAsync_ReturnsTypesSortedByName()
        {
            var wasteTypes = new List<WasteType>
            {
                new WasteType { Id = Guid.NewGuid(), Name = "Plastic", BasePricePerKg = 3m },
                new WasteType { Id = Guid.NewGuid(), Name = "Glass", BasePricePerKg = 2m }
            }.BuildMock();
            _mockwasteTypeRepository.Setup(r => r.Query()).Returns(wasteTypes);

            var result = await _sut.GetWasteTypesAsync();

            result.Select(w => w.Name).Should().Equal("Glass", "Plastic");
            result[0].BasePricePerKg.Should().Be(2m);
        }

        #region CreateRequestAsync

        [Fact]
        public async Task CreateRequestAsync_WithExistingWasteType_WithoutPricingRule_CalculatesPriceCorrectly()
        {
            var wasteTypeId = Guid.NewGuid();
            var citizenId = Guid.NewGuid();

            var wasteType = new WasteType
            {
                Id = wasteTypeId,
                Name = "Plastic",
                BasePricePerKg = 2.0m,
                RequiresSpecialTruck = false
            };
            var wasteTypes = new List<WasteType> { wasteType }.BuildMock();
            _mockwasteTypeRepository.Setup(r => r.Query()).Returns(wasteTypes);

            var emptyPricingRules = new List<PricingRule>().BuildMock();
            _mockpricingRuleRepository.Setup(r => r.Query()).Returns(emptyPricingRules);

            WastePickupRequest? capturedRequest = null;
            _mockrequestRepository.Setup(r => r.AddAsync(It.IsAny<WastePickupRequest>()))
                .Callback<WastePickupRequest>(r => capturedRequest = r)
                .Returns(Task.CompletedTask);

            var dto = new CreateWastePickupRequestDTO
            {
                WasteTypeId = wasteTypeId,
                Weight = 10,
                Location = "Nasr City"
            };

            await _sut.CreateRequestAsync(citizenId, dto);

            capturedRequest.Should().NotBeNull();
            capturedRequest!.Price.Should().Be(20.0m);
            capturedRequest.Status.Should().Be("Pending");
            capturedRequest.CitizenId.Should().Be(citizenId);

            _mockrequestRepository.Verify(r => r.AddAsync(It.IsAny<WastePickupRequest>()), Times.Once);
            _mockrequestRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateRequestAsync_WithExistingWasteTypeAndPricingRule_CalculatesPriceCorrectly()
        {
            var wasteTypeId = Guid.NewGuid();
            var citizenId = Guid.NewGuid();

            var wasteType = new WasteType
            {
                Id = wasteTypeId,
                Name = "Plastic",
                BasePricePerKg = 2.0m,
                RequiresSpecialTruck = false
            };
            var wasteTypes = new List<WasteType> { wasteType }.BuildMock();
            _mockwasteTypeRepository.Setup(r => r.Query()).Returns(wasteTypes);

            var pricingRule = new PricingRule
            {
                Id = Guid.NewGuid(),
                WasteTypeId = wasteTypeId,
                DistanceFee = 5.0m,
                WeightFee = 1.0m,
            };
            var pricingRules = new List<PricingRule> { pricingRule }.BuildMock();
            _mockpricingRuleRepository.Setup(r => r.Query()).Returns(pricingRules);

            WastePickupRequest? capturedRequest = null;
            _mockrequestRepository.Setup(r => r.AddAsync(It.IsAny<WastePickupRequest>()))
                .Callback<WastePickupRequest>(r => capturedRequest = r)
                .Returns(Task.CompletedTask);

            var dto = new CreateWastePickupRequestDTO
            {
                WasteTypeId = wasteTypeId,
                Weight = 5.0f,
                Location = "Nasr City"
            };

            await _sut.CreateRequestAsync(citizenId, dto);

            capturedRequest.Should().NotBeNull();
            capturedRequest!.Price.Should().Be(20.0m);
        }

        [Fact]
        public async Task CreateRequestAsync_WasteTypeNotFound_ThrowsException()
        {
            var emptyWasteTypes = new List<WasteType>().BuildMock();
            _mockwasteTypeRepository.Setup(r => r.Query()).Returns(emptyWasteTypes);

            var dto = new CreateWastePickupRequestDTO
            {
                WasteTypeId = Guid.NewGuid(),
                Weight = 5,
                Location = "Nasr City"
            };

            Func<Task> act = async () => await _sut.CreateRequestAsync(Guid.NewGuid(), dto);

            await act.Should().ThrowAsync<Exception>().WithMessage("Waste Type Not Found");
        }

        #endregion

        #region GetMyRequestsAsync

        [Fact]
        public async Task GetMyRequestsAsync_CitizenHasThreeRequests_ReturnsAllThree()
        {
            var citizenId = Guid.NewGuid();
            var wasteType = new WasteType { Id = Guid.NewGuid(), Name = "Plastic" };

            var requests = new List<WastePickupRequest>
            {
                new WastePickupRequest { Id = Guid.NewGuid(), CitizenId = citizenId, WasteType = wasteType, Status = "Pending" },
                new WastePickupRequest { Id = Guid.NewGuid(), CitizenId = citizenId, WasteType = wasteType, Status = "Assigned" },
                new WastePickupRequest { Id = Guid.NewGuid(), CitizenId = citizenId, WasteType = wasteType, Status = "Completed" },
            }.BuildMock();

            _mockrequestRepository.Setup(r => r.Query()).Returns(requests);

            var result = await _sut.GetMyRequestsAsync(citizenId);

            result.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetMyRequestsAsync_CitizenHasNoRequests_ReturnsEmptyList()
        {
            var emptyRequests = new List<WastePickupRequest>().BuildMock();
            _mockrequestRepository.Setup(r => r.Query()).Returns(emptyRequests);

            var result = await _sut.GetMyRequestsAsync(Guid.NewGuid());

            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        #endregion
    }
}
