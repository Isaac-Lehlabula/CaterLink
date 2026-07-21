import 'package:flutter/foundation.dart';
import 'package:flutter_dotenv/flutter_dotenv.dart';

/// Typed access to environment configuration loaded from `.env`.
///
/// See `.env.example` for the variables this app expects.
abstract final class EnvConfig {
  static String get apiBaseUrl =>
      dotenv.env['API_BASE_URL'] ?? 'http://localhost:5234';

  static String get apiVersion => dotenv.env['API_VERSION'] ?? 'v1';

  static bool get isDebug => kDebugMode;
}
