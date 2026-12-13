using AutoMapper;
using BookStore.Application.Dtos;
using BookStore.Application.IServices;
using BookStore.Application.Shared;
using BookStore.Domain.Entities;
using BookStore.Domain.Enums;
using BookStore.Domain.Interfaces;
using FluentValidation;

namespace BookStore.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IValidator<RegisterDto> _registerValidator;
        private readonly IValidator<LoginDto> _loginValidator;
        private readonly IValidator<UpdateProfileDto> _profileValidator;

        public AuthService(
            IUnitOfWork uow,
            IMapper mapper,
            IPasswordHasher passwordHasher,
            IJwtTokenService jwtTokenService,
            IValidator<RegisterDto> registerValidator,
            IValidator<LoginDto> loginValidator,
            IValidator<UpdateProfileDto> profileValidator)
        {
            _uow = uow;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _profileValidator = profileValidator;
        }

        public async Task<ResponseResult> RegisterAsync(RegisterDto dto)
        {
            var validation = await _registerValidator.ValidateAsync(dto);
            if (!validation.IsValid) return ResponseResult.Invalid(validation);

            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            var exists = await _uow.Repository<User>().AnyAsync(u => u.Email.ToLower() == normalizedEmail);
            if (exists)
                return ResponseResult.Exists("An account with this email already exists", "يوجد حساب بهذا البريد الإلكتروني بالفعل");

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = normalizedEmail,
                PasswordHash = _passwordHasher.Hash(dto.Password),
                PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim(),
                Role = UserRole.Customer
            };

            await _uow.Repository<User>().CreateAsync(user);
            await _uow.SaveAsync();

            var (token, expiresAt) = _jwtTokenService.GenerateToken(user);
            var response = new AuthResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = _mapper.Map<UserDto>(user)
            };

            return ResponseResult.Created(response, "Registration successful", "تم التسجيل بنجاح");
        }

        public async Task<ResponseResult> LoginAsync(LoginDto dto)
        {
            var validation = await _loginValidator.ValidateAsync(dto);
            if (!validation.IsValid) return ResponseResult.Invalid(validation);

            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            var user = await _uow.Repository<User>().GetAsync(u => u.Email.ToLower() == normalizedEmail);
            if (user == null || !_passwordHasher.Verify(dto.Password, user.PasswordHash))
                return ResponseResult.Fail(401, "Invalid email or password", "البريد الإلكتروني أو كلمة المرور غير صحيحة", Result.Unauthorized);

            var (token, expiresAt) = _jwtTokenService.GenerateToken(user);
            var response = new AuthResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = _mapper.Map<UserDto>(user)
            };

            return ResponseResult.Success(response, "Login successful", "تم تسجيل الدخول بنجاح");
        }

        public async Task<ResponseResult> GetMeAsync(int userId)
        {
            var user = await _uow.Repository<User>().GetAsync(u => u.Id == userId, asNoTracking: true);
            if (user == null)
                return ResponseResult.NotFound("User not found", "المستخدم غير موجود");

            return ResponseResult.Success(_mapper.Map<UserDto>(user), "Profile retrieved successfully");
        }

        public async Task<ResponseResult> UpdateProfileAsync(int userId, UpdateProfileDto dto)
        {
            var validation = await _profileValidator.ValidateAsync(dto);
            if (!validation.IsValid) return ResponseResult.Invalid(validation);

            var user = await _uow.Repository<User>().GetAsync(u => u.Id == userId);
            if (user == null)
                return ResponseResult.NotFound("User not found", "المستخدم غير موجود");

            user.FullName = dto.FullName.Trim();
            user.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim();

            _uow.Repository<User>().Update(user);
            await _uow.SaveAsync();

            return ResponseResult.Success(_mapper.Map<UserDto>(user), "Profile updated successfully", "تم تحديث الملف الشخصي بنجاح");
        }
    }
}
