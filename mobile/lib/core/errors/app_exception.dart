/// Base type for exceptions that carry a user-facing message.
sealed class AppException implements Exception {
  const AppException(this.message);

  final String message;

  @override
  String toString() => message;
}

final class NetworkException extends AppException {
  const NetworkException([
    super.message = 'Unable to reach the server. Check your connection.',
  ]);
}

final class ServerException extends AppException {
  const ServerException([
    super.message = 'Something went wrong on our end. Please try again.',
  ]);
}

final class UnauthorizedException extends AppException {
  const UnauthorizedException([
    super.message = 'Your session has expired. Please sign in again.',
  ]);
}
