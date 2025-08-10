using Application.Interfaces.ECommerce.Orders;
using AutoMapper;
using Core.Interfaces.AdminDashboard;
using Core.Interfaces.ECommerce.Orders;
using KafkaProducer.Publisher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ECommerce.Orders
{
    public class OrderServices : IOrderServices
    {


        private readonly IOrderRepository _repository;

        private readonly ITopicPublisher _topicPublisher;
        private readonly IMapper _mapper;




        public OrderServices(IOrderRepository repository, ITopicPublisher topicPublisher, IMapper mapper)
        {
            _repository = repository;
            _topicPublisher = topicPublisher;
            _mapper = mapper;
        }


    }
}
