using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.CommandServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.OutboundServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Model;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Errors;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Repositories;
using AIpaca.Rumbo.Platform.Profiles.Interfaces.Acl;
using AIpaca.Rumbo.Platform.Shared.Application.Model;
using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.CommandServices;

/// <summary>
/// Implements the commands of the Identity &amp; Access Management bounded context.
/// </summary>
/// <param name="userRepository">Repository for account persistence.</param>
/// <param name="tokenService">Issues the session tokens.</param>
/// <param name="hashingService">Hashes and verifies passwords.</param>
/// <param name="profilesContextFacade">Reads the profile tied to an account.</param>
/// <param name="unitOfWork">Coordinates database changes.</param>
public class UserCommandService(
    IUserRepository userRepository,
    ITokenService tokenService,
    IHashingService hashingService,
    IProfilesContextFacade profilesContextFacade,
    IUnitOfWork unitOfWork) : IUserCommandService
{
    /// <summary>
    /// Registers an account, refusing a username that is already in use.
    /// </summary>
    public async Task<Result<User>> Handle(
        SignUpCommand command,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < 8)
            return Result<User>.Failure(
                IamError.InvalidUserData,
                "Password must be at least 8 characters long.");

        if (await userRepository.ExistsByUsernameAsync(command.Username, cancellationToken))
            return Result<User>.Failure(
                IamErrors.UsernameAlreadyTaken, IamError.UsernameAlreadyTaken);

        User user;

        try
        {
            user = new User(command.Username, hashingService.HashPassword(command.Password));
        }
        catch (ArgumentException exception)
        {
            return Result<User>.Failure(IamError.InvalidUserData, exception.Message);
        }

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<User>.Success(user);
    }

    /// <summary>
    /// Authenticates an account and issues a session token for it.
    /// </summary>
    /// <remarks>
    /// An unknown username and a wrong password report the same failure: distinguishing them
    /// would let a stranger discover which accounts exist.
    /// </remarks>
    public async Task<Result<AuthenticatedAccount>> Handle(
        SignInCommand command,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByUsernameAsNoTrackingAsync(
            command.Username, cancellationToken);

        if (user is null ||
            !hashingService.VerifyPassword(command.Password, user.PasswordHash))
            return Result<AuthenticatedAccount>.Failure(
                IamErrors.InvalidCredentials, IamError.InvalidCredentials);

        var token = tokenService.GenerateToken(user);

        // Who they are is this context's answer; what they are is the profile's.
        var profile = await profilesContextFacade.FetchProfileByAccountIdAsync(
            user.Id.Value, cancellationToken);

        return Result<AuthenticatedAccount>.Success(
            new AuthenticatedAccount(
                user,
                token,
                profile?.ProfileId,
                profile?.FullName,
                profile?.ProfileType));
    }

    /// <summary>
    /// Replaces the password of an account, after checking the one in force.
    /// </summary>
    public async Task<Result<User>> Handle(
        ChangePasswordCommand command,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.NewPassword) || command.NewPassword.Length < 8)
            return Result<User>.Failure(
                IamError.InvalidUserData,
                "Password must be at least 8 characters long.");

        var user = await userRepository.FindByIdAsync(
            new UserId(command.UserId), cancellationToken);

        if (user is null)
            return Result<User>.Failure(IamErrors.UserNotFound, IamError.UserNotFound);

        if (!hashingService.VerifyPassword(command.CurrentPassword, user.PasswordHash))
            return Result<User>.Failure(
                IamErrors.InvalidCredentials, IamError.InvalidCredentials);

        try
        {
            user.UpdatePasswordHash(hashingService.HashPassword(command.NewPassword));
        }
        catch (ArgumentException exception)
        {
            return Result<User>.Failure(IamError.InvalidUserData, exception.Message);
        }

        userRepository.Update(user);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<User>.Success(user);
    }
}
