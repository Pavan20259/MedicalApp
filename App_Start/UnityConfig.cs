using System.Web.Mvc;
using MedicalApp.Models;
using MedicalApp.Models.Domain;
using MedicalApp.Repositories;
using MedicalApp.Services;
using Unity;
using Unity.Mvc5;
using Unity.Lifetime;

namespace MedicalApp
{
	public static class UnityConfig
	{
		public static void RegisterComponents()
		{
			var container = new UnityContainer();

			// Register DbContext with PerRequest lifetime
			container.RegisterType<HospitalDbContext>(new HierarchicalLifetimeManager());

			// Register Generic Repositories
			container.RegisterType(typeof(IRepository<>), typeof(Repository<>));

			// Register Specific Repositories
			container.RegisterType<IPatientRepository, PatientRepository>();
			container.RegisterType<IUserRepository, UserRepository>();

			// Register Services
			container.RegisterType<IJwtService, JwtService>();
			container.RegisterType<IPatientService, PatientService>();
			container.RegisterType<IDoctorService, DoctorService>();
			container.RegisterType<IAppointmentService, AppointmentService>();

			DependencyResolver.SetResolver(new UnityDependencyResolver(container));
		}
	}
}