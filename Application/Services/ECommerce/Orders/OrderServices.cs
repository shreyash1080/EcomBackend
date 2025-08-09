using Application.Interfaces.ECommerce.Orders;
using AutoMapper;
using Core.Interfaces.AdminDashboard;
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

       // private readonly IProductRepository _repository;
        private readonly ITopicPublisher _topicPublisher;
        private readonly IMapper _mapper;


        public OrderServices(IProductRepository repository, ITopicPublisher topicPublisher, IMapper mapper)
        {
            // _repository = repository; use order repo IProductRepository for admin add product
            _topicPublisher = topicPublisher;
            _mapper = mapper;
        }


    }
}
