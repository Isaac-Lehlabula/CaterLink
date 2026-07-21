import 'package:caterlink_mobile/app/app.dart';
import 'package:flutter_dotenv/flutter_dotenv.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';

void main() {
  setUpAll(() {
    dotenv.testLoad(
      fileInput: 'API_BASE_URL=http://localhost:5234\nAPI_VERSION=v1',
    );
  });

  testWidgets('CaterLinkApp renders the root screen', (tester) async {
    await tester.pumpWidget(const ProviderScope(child: CaterLinkApp()));
    await tester.pumpAndSettle();

    expect(find.text('CaterLink'), findsWidgets);
  });
}
