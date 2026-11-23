using GiveAID.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider, IConfiguration configuration, IWebHostEnvironment environment)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure database and migrations are applied
            await context.Database.MigrateAsync();

            // 1. Seed Roles (Admin & User)
            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Seed Initial Admin Account (Development-safe credential handling)
            var adminEmail = configuration["SeedAdmin:Email"] ?? "admin@giveaid.org";
            var adminPassword = configuration["SeedAdmin:Password"]
                ?? (environment.IsDevelopment() ? "Admin@12345" : null);

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null && !string.IsNullOrWhiteSpace(adminPassword))
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Give-AID System Administrator",
                    EmailConfirmed = true,
                    IsActive = true,
                    City = "Karachi",
                    Country = "Pakistan",
                    CreatedAt = DateTime.UtcNow
                };

                var createAdmin = await userManager.CreateAsync(adminUser, adminPassword);
                if (createAdmin.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. Seed Sample Donor / Volunteer User (Development only)
            ApplicationUser? sampleUser = null;
            if (environment.IsDevelopment())
            {
                const string demoUserEmail = "sarah.khan@giveaid.org";
                sampleUser = await userManager.FindByEmailAsync(demoUserEmail);
                if (sampleUser == null)
                {
                    sampleUser = new ApplicationUser
                    {
                        UserName = demoUserEmail,
                        Email = demoUserEmail,
                        FullName = "Sarah Khan",
                        PhoneNumber = "+92-300-1234567",
                        Address = "Block 4, Clifton",
                        City = "Karachi",
                        Country = "Pakistan",
                        EmailConfirmed = true,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-15)
                    };

                    var createDemoUser = await userManager.CreateAsync(sampleUser, "User@12345");
                    if (createDemoUser.Succeeded)
                    {
                        await userManager.AddToRoleAsync(sampleUser, "User");
                    }
                }
            }

            // 4. Seed the 7 Core Donation Causes
            if (!await context.Causes.AnyAsync())
            {
                var causes = new List<Cause>
                {
                    new Cause
                    {
                        Title = "Children Welfare",
                        Description = "Providing safe shelter, nutritious meals, warm clothing, and emotional care for orphaned and vulnerable children across underserved communities.",
                        IconClass = "fa-solid fa-children",
                        TargetAmount = 50000m,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Education",
                        Description = "Funding school scholarships, textbooks, digital classrooms, and teacher training so every child can complete quality primary and secondary education.",
                        IconClass = "fa-solid fa-graduation-cap",
                        TargetAmount = 75000m,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Disabled Persons",
                        Description = "Supplying wheelchairs, hearing aids, prosthetics, vocational rehabilitation, and accessible learning spaces for individuals living with disabilities.",
                        IconClass = "fa-solid fa-wheelchair",
                        TargetAmount = 40000m,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Women Welfare",
                        Description = "Empowering women through micro-enterprise grants, maternal healthcare, legal advocacy, and vocational skill workshops for financial independence.",
                        IconClass = "fa-solid fa-person-dress",
                        TargetAmount = 45000m,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Youth Welfare",
                        Description = "Mentorship programs, coding bootcamps, sports leagues, and career placement initiatives guiding young adults toward productive futures.",
                        IconClass = "fa-solid fa-users",
                        TargetAmount = 35000m,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Elderly Care",
                        Description = "Supporting senior citizens with assisted living facilities, regular health checkups, companionship visits, and essential daily medication.",
                        IconClass = "fa-solid fa-heart-pulse",
                        TargetAmount = 30000m,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Healthcare",
                        Description = "Operating mobile medical clinics, emergency maternal care, vaccination drives, and free diagnostic camps in rural and low-income neighborhoods.",
                        IconClass = "fa-solid fa-hospital",
                        TargetAmount = 80000m,
                        IsActive = true
                    }
                };
                await context.Causes.AddRangeAsync(causes);
                await context.SaveChangesAsync();
            }

            // 5. Seed Partner NGOs
            if (!await context.NGOs.AnyAsync())
            {
                var ngos = new List<NGO>
                {
                    new NGO
                    {
                        Name = "HopeBridge Foundation",
                        ShortDescription = "Transforming rural education and child nutrition across 45 community schools.",
                        Description = "HopeBridge Foundation partners with local educators and families to eliminate barriers to schooling. Through free daily school meals, digital literacy labs, and merit scholarships, HopeBridge has helped over 14,000 children stay in school.",
                        RegistrationNumber = "NGO-2016-8841",
                        Email = "contact@hopebridge.org",
                        Phone = "+92-21-35550101",
                        Address = "42 Shahrah-e-Faisal, Karachi",
                        WebsiteUrl = "https://example.org/hopebridge",
                        IsActive = true
                    },
                    new NGO
                    {
                        Name = "CareFirst Medical Relief",
                        ShortDescription = "Mobile health clinics and free surgical camps serving remote districts.",
                        Description = "CareFirst Medical Relief deploys fully equipped mobile diagnostic vans and volunteer physicians to areas without hospital access, delivering preventive screenings, maternal healthcare, and essential medicines free of charge.",
                        RegistrationNumber = "NGO-2014-4419",
                        Email = "info@carefirstrelief.org",
                        Phone = "+92-21-35550202",
                        Address = "18 PECHS Block 6, Karachi",
                        WebsiteUrl = "https://example.org/carefirst",
                        IsActive = true
                    },
                    new NGO
                    {
                        Name = "EnableLife Trust",
                        ShortDescription = "Mobility aids, inclusive education, and vocational training for persons with disabilities.",
                        Description = "EnableLife Trust champions dignity and independence for children and adults with physical and sensory disabilities through custom mobility devices, physical therapy clinics, and accessible workplace partnerships.",
                        RegistrationNumber = "NGO-2018-9920",
                        Email = "support@enablelifetrust.org",
                        Phone = "+92-42-35550303",
                        Address = "77 Gulberg III, Lahore",
                        WebsiteUrl = "https://example.org/enablelife",
                        IsActive = true
                    },
                    new NGO
                    {
                        Name = "GoldenYears Senior Sanctuary",
                        ShortDescription = "Compassionate residential care, geriatric wellness, and community centers for elders.",
                        Description = "GoldenYears Senior Sanctuary ensures no senior citizen faces aging alone by providing safe residential homes, physiotherapy, nutritional counseling, and intergenerational community programs.",
                        RegistrationNumber = "NGO-2019-1127",
                        Email = "hello@goldenyears.org",
                        Phone = "+92-51-35550404",
                        Address = "12 F-7 Markaz, Islamabad",
                        WebsiteUrl = "https://example.org/goldenyears",
                        IsActive = true
                    }
                };
                await context.NGOs.AddRangeAsync(ngos);
                await context.SaveChangesAsync();
            }

            // 6. Seed Corporate & Institutional Partners
            if (!await context.Partners.AnyAsync())
            {
                var partners = new List<Partner>
                {
                    new Partner
                    {
                        Name = "Horizon Tech Solutions",
                        Description = "Providing cloud infrastructure, digital literacy labs, and employee matching gift programs.",
                        WebsiteUrl = "https://example.com/horizontech",
                        PartnershipType = "Platinum Technology Partner",
                        IsActive = true
                    },
                    new Partner
                    {
                        Name = "MedCore Pharmaceuticals",
                        Description = "Supplying essential medicines and diagnostic kits for mobile healthcare drives.",
                        WebsiteUrl = "https://example.com/medcore",
                        PartnershipType = "Healthcare Partner",
                        IsActive = true
                    },
                    new Partner
                    {
                        Name = "GreenValley Logistics",
                        Description = "Zero-cost cold-chain and relief supply transportation across nationwide disaster and welfare zones.",
                        WebsiteUrl = "https://example.com/greenvalley",
                        PartnershipType = "Logistics Sponsor",
                        IsActive = true
                    },
                    new Partner
                    {
                        Name = "Unity Commercial Bank",
                        Description = "Matching community micro-grants for women-led small businesses and youth vocational fellowships.",
                        WebsiteUrl = "https://example.com/unitybank",
                        PartnershipType = "Financial Impact Partner",
                        IsActive = true
                    }
                };
                await context.Partners.AddRangeAsync(partners);
                await context.SaveChangesAsync();
            }

            // 7. Seed Upcoming & Completed Programmes
            if (!await context.Programmes.AnyAsync())
            {
                var hopeBridge = await context.NGOs.FirstAsync(n => n.Name.Contains("HopeBridge"));
                var careFirst = await context.NGOs.FirstAsync(n => n.Name.Contains("CareFirst"));
                var enableLife = await context.NGOs.FirstAsync(n => n.Name.Contains("EnableLife"));

                var programmes = new List<Programme>
                {
                    new Programme
                    {
                        Title = "Back-to-School Backpack & Book Drive 2026",
                        ShortDescription = "Distributing 2,500 complete school kits and tablets to rural students.",
                        Description = "Join volunteers and educators for a full-day community distribution event equipping 2,500 primary and middle school students with backpacks, textbooks, solar study lamps, and geometry sets.",
                        StartDate = DateTime.UtcNow.AddDays(14),
                        EndDate = DateTime.UtcNow.AddDays(14).AddHours(6),
                        Location = "HopeBridge Community Campus, Thatta District",
                        MaxParticipants = 120,
                        Status = "Upcoming",
                        IsFeatured = true,
                        NGOId = hopeBridge.Id
                    },
                    new Programme
                    {
                        Title = "Free Mobile Eye & General Health Camp",
                        ShortDescription = "Two-day free medical screening, cataract assessment, and pharmacy camp.",
                        Description = "Volunteer doctors, nurses, and coordinators are needed to assist over 800 patients with blood pressure checks, vision testing, prescription glasses, and pediatric consultations.",
                        StartDate = DateTime.UtcNow.AddDays(24),
                        EndDate = DateTime.UtcNow.AddDays(25),
                        Location = "Lyari Community Welfare Hall, Karachi",
                        MaxParticipants = 80,
                        Status = "Upcoming",
                        IsFeatured = true,
                        NGOId = careFirst.Id
                    },
                    new Programme
                    {
                        Title = "Inclusive Digital Skills & Wheelchair Mobility Workshop",
                        ShortDescription = "Fitting custom wheelchairs and hosting accessible IT career workshops.",
                        Description = "EnableLife Trust is hosting a regional mobility clinic paired with an accessible web-development and freelancing workshop for 150 young adults with physical disabilities.",
                        StartDate = DateTime.UtcNow.AddDays(35),
                        EndDate = DateTime.UtcNow.AddDays(35).AddHours(7),
                        Location = "Alhamra Cultural Complex, Lahore",
                        MaxParticipants = 60,
                        Status = "Upcoming",
                        IsFeatured = true,
                        NGOId = enableLife.Id
                    },
                    new Programme
                    {
                        Title = "Winter Warmth & Blankets Relief Campaign",
                        ShortDescription = "Delivered 3,000 thermal blankets and winter coats to northern mountain villages.",
                        Description = "Completed humanitarian relief drive in collaboration with local volunteers, reaching 650 families before peak winter temperatures arrived.",
                        StartDate = DateTime.UtcNow.AddDays(-30),
                        EndDate = DateTime.UtcNow.AddDays(-28),
                        Location = "Swat Valley Relief Center",
                        MaxParticipants = 100,
                        Status = "Completed",
                        IsFeatured = false,
                        NGOId = hopeBridge.Id
                    }
                };
                await context.Programmes.AddRangeAsync(programmes);
                await context.SaveChangesAsync();
            }

            // 8. Seed Sample Donations (so Dashboard statistics are immediately alive)
            if (!await context.Donations.AnyAsync() && sampleUser != null)
            {
                var eduCause = await context.Causes.FirstAsync(c => c.Title == "Education");
                var healthCause = await context.Causes.FirstAsync(c => c.Title == "Healthcare");
                var childrenCause = await context.Causes.FirstAsync(c => c.Title == "Children Welfare");
                var hopeBridge = await context.NGOs.FirstAsync(n => n.Name.Contains("HopeBridge"));
                var careFirst = await context.NGOs.FirstAsync(n => n.Name.Contains("CareFirst"));

                var donations = new List<Donation>
                {
                    new Donation
                    {
                        TransactionReference = "GA-20261110-1001",
                        UserId = sampleUser.Id,
                        CauseId = eduCause.Id,
                        NGOId = hopeBridge.Id,
                        Amount = 250.00m,
                        DonorName = sampleUser.FullName,
                        DonorEmail = sampleUser.Email!,
                        DonorPhone = sampleUser.PhoneNumber,
                        Message = "Happy to support school kits for rural students!",
                        PaymentMethod = "Simulated Visa",
                        MaskedCardNumber = "**** 4242",
                        PaymentStatus = "Completed",
                        DonationDate = DateTime.UtcNow.AddDays(-12)
                    },
                    new Donation
                    {
                        TransactionReference = "GA-20261118-1002",
                        UserId = sampleUser.Id,
                        CauseId = healthCause.Id,
                        NGOId = careFirst.Id,
                        Amount = 500.00m,
                        DonorName = sampleUser.FullName,
                        DonorEmail = sampleUser.Email!,
                        DonorPhone = sampleUser.PhoneNumber,
                        Message = "For the upcoming free mobile medical camp.",
                        PaymentMethod = "Simulated Mastercard",
                        MaskedCardNumber = "**** 8819",
                        PaymentStatus = "Completed",
                        DonationDate = DateTime.UtcNow.AddDays(-4)
                    },
                    new Donation
                    {
                        TransactionReference = "GA-20261121-1003",
                        UserId = sampleUser.Id,
                        CauseId = childrenCause.Id,
                        NGOId = hopeBridge.Id,
                        Amount = 150.00m,
                        DonorName = sampleUser.FullName,
                        DonorEmail = sampleUser.Email!,
                        PaymentMethod = "Simulated Visa",
                        MaskedCardNumber = "**** 4242",
                        PaymentStatus = "Completed",
                        DonationDate = DateTime.UtcNow.AddDays(-1)
                    }
                };
                await context.Donations.AddRangeAsync(donations);
                await context.SaveChangesAsync();
            }

            // 9. Seed About Us CMS Sections (All 7 required sections)
            if (!await context.AboutSections.AnyAsync())
            {
                var aboutSections = new List<AboutSection>
                {
                    new AboutSection
                    {
                        SectionKey = "ReadAboutUs",
                        Title = "Read About Us",
                        Subtitle = "Connecting Compassionate Donors with Verified Grassroots NGOs",
                        Content = "Give-AID was founded with a singular belief: generosity achieves its greatest impact when transparency, accountability, and community collaboration come together. We unite vetted non-governmental organizations across education, healthcare, disability support, women's empowerment, youth mentorship, and elder care onto one trusted digital platform.",
                        DisplayOrder = 1
                    },
                    new AboutSection
                    {
                        SectionKey = "WhatWeDo",
                        Title = "What We Do",
                        Subtitle = "Bridging Resources, Volunteers, and Frontline Welfare Programmes",
                        Content = "We verify partner NGOs, spotlight urgent welfare causes, process transparent cause-based donations, and mobilize volunteers for on-ground community programmes. Every contribution is tracked with clear transaction references and cause allocations.",
                        DisplayOrder = 2
                    },
                    new AboutSection
                    {
                        SectionKey = "OurMission",
                        Title = "Our Mission",
                        Subtitle = "Zero Friction Between Willing Hearts and Urgent Needs",
                        Content = "Our mission is to democratize philanthropy by making it effortless for individuals and corporate partners to fund high-impact social initiatives, volunteer in local welfare drives, and track real-world outcomes.",
                        DisplayOrder = 3
                    },
                    new AboutSection
                    {
                        SectionKey = "OurTeam",
                        Title = "Our Team",
                        Subtitle = "Dedicated Social Innovators, Technologists & Field Coordinators",
                        Content = "Led by experienced nonprofit auditors, software engineers, and regional welfare coordinators, the Give-AID team works year-round to verify partner projects and ensure every campaign maintains high ethical standards.",
                        DisplayOrder = 4
                    },
                    new AboutSection
                    {
                        SectionKey = "Careers",
                        Title = "Careers at Give-AID",
                        Subtitle = "Build Technology and Programmes That Change Lives",
                        Content = "We welcome passionate field coordinators, grant auditors, community outreach specialists, and full-stack developers. Reach out via our Contact Us page or Help Centre to explore fellowships and open roles.",
                        DisplayOrder = 5
                    },
                    new AboutSection
                    {
                        SectionKey = "OurAchievements",
                        Title = "Our Achievements",
                        Subtitle = "Measurable Impact Across Communities",
                        Content = "Since inception, Give-AID partner organizations have funded over 14,000 student scholarships, operated 120+ free mobile medical camps, distributed 4,500 assistive mobility devices, and mobilized thousands of active community volunteers.",
                        DisplayOrder = 6
                    },
                    new AboutSection
                    {
                        SectionKey = "OurSupporters",
                        Title = "Our Supporters",
                        Subtitle = "Powered by Everyday Donors and Civic-Minded Institutions",
                        Content = "From individual monthly donors to corporate logistics and healthcare partners, our supporters form the backbone of every school kit delivered, clinic staffed, and family uplifted.",
                        DisplayOrder = 7
                    }
                };
                await context.AboutSections.AddRangeAsync(aboutSections);
                await context.SaveChangesAsync();
            }

            // 10. Seed Help Centre FAQs
            if (!await context.HelpCentre.AnyAsync())
            {
                var faqs = new List<HelpCentreItem>
                {
                    new HelpCentreItem
                    {
                        Category = "Donations",
                        Question = "How do I donate to a specific welfare cause?",
                        Answer = "Log in to your Give-AID user account, navigate to the 'Donate' page, choose your preferred cause (such as Education, Healthcare, or Children Welfare), enter your contribution amount, and complete the simulated checkout. You will immediately receive a unique transaction reference code.",
                        DisplayOrder = 1
                    },
                    new HelpCentreItem
                    {
                        Category = "Security",
                        Question = "Does Give-AID store my credit or debit card details?",
                        Answer = "Never. Give-AID uses a secure demonstration payment gateway that validates card formatting without ever saving full card numbers or CVV codes in the database. Only a masked reference (such as **** 4242) and transaction ID are stored for your receipt.",
                        DisplayOrder = 2
                    },
                    new HelpCentreItem
                    {
                        Category = "Volunteering",
                        Question = "How can I participate in an upcoming NGO programme?",
                        Answer = "Browse the 'Programmes' page, click 'View Details' on any upcoming event, and click 'Express Interest to Participate' while logged in. Your registration will appear in 'My Programme Interests' and notify the organizing team.",
                        DisplayOrder = 3
                    },
                    new HelpCentreItem
                    {
                        Category = "Support",
                        Question = "How do I contact an administrator if I have a question?",
                        Answer = "You can submit a message anytime through the 'Contact Us' page or from 'My Queries' inside your User Dashboard. Administrators respond directly inside your query thread so you can track the complete conversation.",
                        DisplayOrder = 4
                    }
                };
                await context.HelpCentre.AddRangeAsync(faqs);
                await context.SaveChangesAsync();
            }
        }
    }
}