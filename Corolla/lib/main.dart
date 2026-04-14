import 'package:flutter/material.dart';
import 'package:flutter_embed_unity/flutter_embed_unity.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';

void main() {
  runApp(const ProviderScope(child: MyCorollaApp()));
}

class CoinNotifier extends Notifier<int> {
  int _unbatchedCoins = 0;

  @override
  int build() {
    return 0;
  }

  void collectCoin() {
    state++;
    _unbatchedCoins++;

    if (_unbatchedCoins >= 10) {
      _executeFirestoreBatch();
    }
  }

  Future<void> _executeFirestoreBatch() async {
    final batchSize = _unbatchedCoins;
    _unbatchedCoins = 0;

    debugPrint("🔥 FIRESTORE BATCH: Writing $batchSize coins to database...");
    await Future.delayed(const Duration(milliseconds: 500));
    debugPrint("🔥 FIRESTORE BATCH: Successfully synced total of $state coins.");
  }
}

final coinProvider = NotifierProvider<CoinNotifier, int>(CoinNotifier.new);

class MyCorollaApp extends StatelessWidget {
  const MyCorollaApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'MyCorolla PoC',
      theme: ThemeData.dark(),
      home: const PoCMainScreen(),
    );
  }
}

class PoCMainScreen extends ConsumerStatefulWidget {
  const PoCMainScreen({super.key});

  @override
  ConsumerState<PoCMainScreen> createState() => _PoCMainScreenState();
}

class _PoCMainScreenState extends ConsumerState<PoCMainScreen> {
  bool _isSceneLoaded = false;

  static final _fixedLocaleFormatter = NumberFormat.decimalPatternDigits(
    locale: 'en_gb',
    decimalDigits: 6,
  );

  final List<List<double>> _gpsWaypoints = [
    [52.22970, 21.01220],
    [52.22990, 21.01200],
    [52.22990, 21.01240],
    [52.22950, 21.01240],
    [52.22950, 21.01200],
    [52.22970, 21.01200]
  ];
  int _currentWaypointIndex = 0;

  @override
  Widget build(BuildContext context) {
    final coinCount = ref.watch(coinProvider);

    return Scaffold(
      appBar: AppBar(
        title: const Text('MyCorolla Bridge PoC'),
        actions: [
          Center(
            child: Padding(
              padding: const EdgeInsets.only(right: 16.0),
              child: Text(
                'Status: ${_isSceneLoaded ? "Connected" : "Loading..."}',
                style: TextStyle(
                  color: _isSceneLoaded ? Colors.greenAccent : Colors.orange,
                  fontWeight: FontWeight.bold,
                ),
              ),
            ),
          )
        ],
      ),
      body: Stack(
        children: [
          EmbedUnity(
            onMessageFromUnity: _handleMessageFromUnity,
          ),
          Positioned(
            top: 16,
            left: 16,
            child: Container(
              padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
              decoration: BoxDecoration(
                color: Colors.black87,
                borderRadius: BorderRadius.circular(20),
                border: Border.all(color: Colors.amber, width: 2),
              ),
              child: Row(
                children: [
                  const Icon(Icons.monetization_on, color: Colors.amber),
                  const SizedBox(width: 8),
                  Text(
                    'Coins: $coinCount',
                    style: const TextStyle(fontSize: 24, fontWeight: FontWeight.bold),
                  ),
                ],
              ),
            ),
          ),
          Positioned(
            bottom: 32,
            left: 16,
            right: 16,
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                ElevatedButton.icon(
                  icon: const Icon(Icons.location_on),
                  label: const Text('Send Next GPS Waypoint'),
                  style: ElevatedButton.styleFrom(
                    padding: const EdgeInsets.all(16),
                    backgroundColor: Colors.blueAccent,
                  ),
                  onPressed: _isSceneLoaded ? _sendNextGpsWaypoint : null,
                ),
                const SizedBox(height: 10),
                ElevatedButton.icon(
                  icon: const Icon(Icons.fast_forward),
                  label: const Text('Simulate Rapid Coin Collection (Trigger Batching)'),
                  style: ElevatedButton.styleFrom(
                    padding: const EdgeInsets.all(16),
                    backgroundColor: Colors.amber.shade700,
                  ),
                  onPressed: () {
                    for (int i = 0; i < 10; i++) {
                      _handleMessageFromUnity("CoinCollected");
                    }
                  },
                )
              ],
            ),
          ),
        ],
      ),
    );
  }

  void _handleMessageFromUnity(String data) {
    if (data == "scene_loaded") {
      setState(() => _isSceneLoaded = true);
      debugPrint("Unity Scene Loaded Successfully");
    }
    else if (data == "CoinCollected") {
      ref.read(coinProvider.notifier).collectCoin();
    }
  }

  void _sendNextGpsWaypoint() {
    final lat = _gpsWaypoints[_currentWaypointIndex][0];
    final lng = _gpsWaypoints[_currentWaypointIndex][1];

    final safeLat = _fixedLocaleFormatter.format(lat);
    final safeLng = _fixedLocaleFormatter.format(lng);
    final messagePayload = "$safeLat,$safeLng";

    debugPrint("Sending GPS to Unity: $messagePayload");

    sendToUnity(
      "Player",
      "UpdateGPS",
      messagePayload,
    );

    setState(() {
      _currentWaypointIndex = (_currentWaypointIndex + 1) % _gpsWaypoints.length;
    });
  }
}