using BookMyDoctor.Repositories.Repository;
using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Repository.Repositories.IRepository;
using BookMyDoctor.Repository.Repositories.RepositoriesBase;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BookMyDoctor.Repository.Repositories
{
    public class InitializationRepository : RepositoryBase, IInitializationRepository
    {
        private readonly AppDbContext _context;

        public InitializationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task ResetAndSeedDatabaseAsync()
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Appointments.ExecuteDeleteAsync();
                await _context.DoctorLeaves.ExecuteDeleteAsync();
                await _context.UserHospitalMappings.ExecuteDeleteAsync();

                var currentAdmin = await _context.Users.FirstOrDefaultAsync(u => u.Email == "admin@bookmydoctor.com");
                int adminId = currentAdmin?.Id ?? -1;

                await _context.Appointments.ExecuteDeleteAsync();
                await _context.DoctorLeaves.ExecuteDeleteAsync();

                await _context.UserHospitalMappings.Where(uhm => uhm.UserId != adminId).ExecuteDeleteAsync();
                await _context.UserDesignations.Where(ud => ud.UserId != adminId).ExecuteDeleteAsync();
                await _context.Doctors.Where(d => d.UserId != adminId).ExecuteDeleteAsync();
                await _context.Users.Where(u => u.Id != adminId).ExecuteDeleteAsync();

                if (!await _context.StatusLookups.AnyAsync())
                {
                    _context.StatusLookups.AddRange(
                        new StatusLookup { Name = "Open" },
                        new StatusLookup { Name = "Closed" },
                        new StatusLookup { Name = "Cancelled" }
                    );
                }

                if (!await _context.RoleLookUps.AnyAsync())
                {
                    _context.RoleLookUps.AddRange(
                        new RoleLookUp { Name = "Doctor" },
                        new RoleLookUp { Name = "Patient" },
                        new RoleLookUp { Name = "Admin" }
                    );
                }

                if (!await _context.CountryCodeLookups.AnyAsync())
                {
                    _context.CountryCodeLookups.Add(new CountryCodeLookup { CountryName = "India", Isocode = "IN", DialCode = "+91" });
                }

                if (!await _context.CountryLookups.AnyAsync())
                    _context.CountryLookups.Add(new CountryLookup { Name = "India" });

                await _context.SaveChangesAsync(); 

                if (!await _context.StateLookups.AnyAsync())
                {
                    var indiaId = await _context.CountryLookups.Where(c => c.Name == "India").Select(c => c.Id).FirstAsync();
                    _context.StateLookups.Add(new StateLookup { Name = "Maharashtra", CountryId = indiaId });
                }

                if (!await _context.DepartmentLookups.AnyAsync())
                {
                    _context.DepartmentLookups.AddRange(
                        new DepartmentLookup { Name = "Cardiology" },
                        new DepartmentLookup { Name = "Neurology" },
                        new DepartmentLookup { Name = "Orthopedics" }
                    );
                }

                if (!await _context.SpecializationLookups.AnyAsync())
                {
                    _context.SpecializationLookups.AddRange(
                        new SpecializationLookup { Name = "Interventional Cardiology" },
                        new SpecializationLookup { Name = "Pediatric Neurology" },
                        new SpecializationLookup { Name = "Joint Replacement" }
                    );
                }

                await _context.SaveChangesAsync(); 


                if (!await _context.Hospitals.AnyAsync())
                {
                    var countryId = await _context.CountryLookups.Select(c => c.Id).FirstAsync();
                    var stateId = await _context.StateLookups.Select(s => s.Id).FirstAsync();

                    _context.Hospitals.AddRange(
                        new Hospital { Name = "Apollo City Hospital", RegistrationNumber = "REG-1001", Location = "Mumbai Central", CountryId = countryId, StateId = stateId, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = 1, UpdatedBy = 1 },
                        new Hospital { Name = "City General Hospital", RegistrationNumber = "REG-1002", Location = "Andheri West", CountryId = countryId, StateId = stateId, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = 1, UpdatedBy = 1 },
                        new Hospital { Name = "Suburban Care Clinic", RegistrationNumber = "REG-1003", Location = "Bandra East", CountryId = countryId, StateId = stateId, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = 1, UpdatedBy = 1 }
                    );
                    await _context.SaveChangesAsync();
                }

                var adminRoleIdFinal = await _context.RoleLookUps.Where(r => r.Name == "Admin").Select(r => r.Id).FirstAsync();
                var doctorRoleId = await _context.RoleLookUps.Where(r => r.Name == "Doctor").Select(r => r.Id).FirstAsync();
                var countryCodeId = await _context.CountryCodeLookups.Select(c => c.Id).FirstAsync();

                var hospitals = await _context.Hospitals.ToListAsync();
                var departments = await _context.DepartmentLookups.ToListAsync();
                var specializations = await _context.SpecializationLookups.ToListAsync();

                var adminUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == "admin@bookmydoctor.com");
                if (adminUser == null)
                {
                    adminUser = new User { FullName = "System Admin", Email = "admin@bookmydoctor.com", PhoneNumber = "0000000000", Password = "Password@123", CountryCode = countryCodeId, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = 1, UpdatedBy = 1 };
                    _context.Users.Add(adminUser);
                    await _context.SaveChangesAsync();

                    _context.UserDesignations.Add(new UserDesignation { UserId = adminUser.Id, RoleId = adminRoleIdFinal, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = 1, UpdatedBy = 1 });
                    await _context.SaveChangesAsync();
                }

                var newUsers = new List<User>
                {
                    new User { FullName = "Dr. John Smith", Email = "smith@bookmydoctor.com", PhoneNumber = "9876543210", Password = "Password@123", CountryCode = countryCodeId, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new User { FullName = "Dr. Sarah Adams", Email = "adams@bookmydoctor.com", PhoneNumber = "9876543211", Password = "Password@123", CountryCode = countryCodeId, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new User { FullName = "Dr. Emily Chen", Email = "chen@bookmydoctor.com", PhoneNumber = "9876543212", Password = "Password@123", CountryCode = countryCodeId, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new User { FullName = "Dr. Michael Brown", Email = "brown@bookmydoctor.com", PhoneNumber = "9876543213", Password = "Password@123", CountryCode = countryCodeId, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new User { FullName = "Dr. Lisa Ray", Email = "ray@bookmydoctor.com", PhoneNumber = "9876543214", Password = "Password@123", CountryCode = countryCodeId, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id }
                };
                _context.Users.AddRange(newUsers);
                await _context.SaveChangesAsync(); 

                _context.Doctors.AddRange(
                    new Doctor { DoctorName = newUsers[0].FullName, UserId = newUsers[0].Id, AppointmentSlotTime = 15, DayStartTime = new TimeOnly(8, 0), DayEndTime = new TimeOnly(14, 0), CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                    new Doctor { DoctorName = newUsers[1].FullName, UserId = newUsers[1].Id, AppointmentSlotTime = 30, DayStartTime = new TimeOnly(9, 0), DayEndTime = new TimeOnly(17, 0), CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                    new Doctor { DoctorName = newUsers[2].FullName, UserId = newUsers[2].Id, AppointmentSlotTime = 20, DayStartTime = new TimeOnly(10, 0), DayEndTime = new TimeOnly(18, 0), CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                    new Doctor { DoctorName = newUsers[3].FullName, UserId = newUsers[3].Id, AppointmentSlotTime = 45, DayStartTime = new TimeOnly(12, 0), DayEndTime = new TimeOnly(20, 0), CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                    new Doctor { DoctorName = newUsers[4].FullName, UserId = newUsers[4].Id, AppointmentSlotTime = 10, DayStartTime = new TimeOnly(7, 0), DayEndTime = new TimeOnly(13, 0), CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now }
                );

                _context.UserDesignations.AddRange(
                    new UserDesignation { UserId = newUsers[0].Id, RoleId = doctorRoleId, DepartmentId = departments[0 % departments.Count].Id, SpecializationId = specializations[0 % specializations.Count].Id, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new UserDesignation { UserId = newUsers[1].Id, RoleId = doctorRoleId, DepartmentId = departments[1 % departments.Count].Id, SpecializationId = specializations[1 % specializations.Count].Id, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new UserDesignation { UserId = newUsers[2].Id, RoleId = doctorRoleId, DepartmentId = departments[2 % departments.Count].Id, SpecializationId = specializations[2 % specializations.Count].Id, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new UserDesignation { UserId = newUsers[3].Id, RoleId = doctorRoleId, DepartmentId = departments[3 % departments.Count].Id, SpecializationId = specializations[3 % specializations.Count].Id, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new UserDesignation { UserId = newUsers[4].Id, RoleId = doctorRoleId, DepartmentId = departments[4 % departments.Count].Id, SpecializationId = specializations[4 % specializations.Count].Id, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id }
                );

                _context.UserHospitalMappings.AddRange(
                    new UserHospitalMapping { UserId = newUsers[0].Id, HospitalId = hospitals[0 % hospitals.Count].Id, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new UserHospitalMapping { UserId = newUsers[1].Id, HospitalId = hospitals[1 % hospitals.Count].Id, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new UserHospitalMapping { UserId = newUsers[2].Id, HospitalId = hospitals[2 % hospitals.Count].Id, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new UserHospitalMapping { UserId = newUsers[3].Id, HospitalId = hospitals[3 % hospitals.Count].Id, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id },
                    new UserHospitalMapping { UserId = newUsers[4].Id, HospitalId = hospitals[4 % hospitals.Count].Id, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, CreatedBy = adminUser.Id, UpdatedBy = adminUser.Id }
                );

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                HandleError(ex);
                throw;
            }
        }
    }
}