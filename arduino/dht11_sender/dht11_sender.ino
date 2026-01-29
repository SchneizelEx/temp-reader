#include <ESP8266WiFi.h>
#include <DHT.h>

// User Config
#define DHTPIN D4     // ขาที่ต่อ DATA ของ DHT11 (ถ้าใช้ NodeMCU บางรุ่นอาจต้องแก้เป็น GPIO number)
#define DHTTYPE DHT11 // รุ่น Sensor

DHT dht(DHTPIN, DHTTYPE);

void setup() {
  Serial.begin(9600); // ต้องตรงกับฝั่ง C#
  dht.begin();
  
  // รอให้ Serial พร้อม (optional)
  delay(1000);
  Serial.println("System Ready");
}

void loop() {
  // รอสักพักระหว่างการอ่านค่า
  delay(2000);

  // อ่านค่าความชื้น
  float h = dht.readHumidity();
  // อ่านค่าอุณหภูมิ (Celsius)
  float t = dht.readTemperature();

  // เช็คว่าอ่านค่าได้หรือไม่
  if (isnan(h) || isnan(t)) {
    Serial.println("Failed to read from DHT sensor!");
    return;
  }

  // ส่งข้อมูลในรูปแบบ T:xx.xx|H:xx.xx
  // ตัวอย่าง: T:25.50|H:60.20
  Serial.print("T:");
  Serial.print(t);
  Serial.print("|H:");
  Serial.println(h);
}
