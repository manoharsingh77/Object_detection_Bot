#include <WiFi.h>
#include <WebServer.h>

// WiFi Credentials
const char* ssid = "RADHE_RADHE";
const char* password = "radhe radhe";

// Motor GPIO Pins
#define IN1 5   // Input 1 for Motor A
#define IN2 18  // Input 2 for Motor A
#define IN3 19  // Input 1 for Motor B
#define IN4 21  // Input 2 for Motor B

WebServer server(80);

void setup() {
  Serial.begin(115200);

  // Motor A pins
  pinMode(IN1, OUTPUT);
  pinMode(IN2, OUTPUT);

  // Motor B pins
  pinMode(IN3, OUTPUT);
  pinMode(IN4, OUTPUT);

  // Connect to Wi-Fi
  WiFi.begin(ssid, password);
  while (WiFi.status() != WL_CONNECTED) {
    delay(1000);
    Serial.println("Connecting to WiFi...");
  }
  Serial.println("Connected to WiFi!");
  Serial.print("IP address: ");
  Serial.println(WiFi.localIP());

  // Set up routes
  server.on("/", handleRoot);
  server.on("/forward", handleForward);
  server.on("/backward", handleBackward);
  server.on("/left", handleLeft);
  server.on("/right", handleRight);
  server.on("/stop", handleStop);

  server.begin();
}

void handleRoot() {
  String html = "<html><body>";
  html += "<h1>Robot Control</h1>";
  html += "<button onclick=\"location.href='/forward'\">Move Forward</button><br>";
  html += "<button onclick=\"location.href='/backward'\">Move Backward</button><br>";
  html += "<button onclick=\"location.href='/left'\">Turn Left</button><br>";
  html += "<button onclick=\"location.href='/right'\">Turn Right</button><br>";
  html += "<button onclick=\"location.href='/stop'\">Stop</button><br>";
  html += "</body></html>";
  server.send(200, "text/html", html);
}

void handleForward() {
  Serial.println("Moving Forward");
  digitalWrite(IN1, HIGH);
  digitalWrite(IN2, LOW);
  digitalWrite(IN3, HIGH);
  digitalWrite(IN4, LOW);
  server.send(200, "text/html", "<html><body><h2>Moving Forward</h2><a href='/'>Back</a></body></html>");
}

void handleBackward() {
  Serial.println("Moving Backward");
  digitalWrite(IN1, LOW);
  digitalWrite(IN2, HIGH);
  digitalWrite(IN3, LOW);
  digitalWrite(IN4, HIGH);
  server.send(200, "text/html", "<html><body><h2>Moving Backward</h2><a href='/'>Back</a></body></html>");
}

void handleLeft() {
  Serial.println("Turning Left");
  digitalWrite(IN1, LOW);
  digitalWrite(IN2, HIGH);
  digitalWrite(IN3, HIGH);
  digitalWrite(IN4, LOW);
  server.send(200, "text/html", "<html><body><h2>Turning Left</h2><a href='/'>Back</a></body></html>");
}

void handleRight() {
  Serial.println("Turning Right");
  digitalWrite(IN1, HIGH);
  digitalWrite(IN2, LOW);
  digitalWrite(IN3, LOW);
  digitalWrite(IN4, HIGH);
  server.send(200, "text/html", "<html><body><h2>Turning Right</h2><a href='/'>Back</a></body></html>");
}

void handleStop() {
  Serial.println("Stopping");
  digitalWrite(IN1, LOW);
  digitalWrite(IN2, LOW);
  digitalWrite(IN3, LOW);
  digitalWrite(IN4, LOW);
  server.send(200, "text/html", "<html><body><h2>Stopped</h2><a href='/'>Back</a></body></html>");
}

void loop() {
  server.handleClient();
}