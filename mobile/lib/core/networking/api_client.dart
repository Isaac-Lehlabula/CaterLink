import 'package:dio/dio.dart';

import '../config/env_config.dart';

/// Shared Dio HTTP client for all feature repositories.
///
/// Auth-token attachment and refresh-token interceptors are added in the
/// authentication phase; this is the transport foundation they build on.
class ApiClient {
  ApiClient() : _dio = _buildDio();

  final Dio _dio;

  Dio get client => _dio;

  static Dio _buildDio() {
    final dio = Dio(
      BaseOptions(
        baseUrl: '${EnvConfig.apiBaseUrl}/api/${EnvConfig.apiVersion}',
        connectTimeout: const Duration(seconds: 15),
        receiveTimeout: const Duration(seconds: 15),
      ),
    );

    if (EnvConfig.isDebug) {
      dio.interceptors.add(
        LogInterceptor(requestBody: true, responseBody: true),
      );
    }

    return dio;
  }
}
