-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: AfetYardimSistemi
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `AfetYardimSistemi`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `AfetYardimSistemi` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `AfetYardimSistemi`;

--
-- Table structure for table `__efmigrationshistory`
--

DROP TABLE IF EXISTS `__efmigrationshistory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `ProductVersion` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `__efmigrationshistory`
--

LOCK TABLES `__efmigrationshistory` WRITE;
/*!40000 ALTER TABLE `__efmigrationshistory` DISABLE KEYS */;
INSERT INTO `__efmigrationshistory` VALUES ('20260407093021_InitialCreate','9.0.0'),('20260507170017_UpdateTalepModel','9.0.0'),('20260511165743_UpdateKaynakModel','9.0.0'),('20260513125801_AddDurumToTalep','9.0.0');
/*!40000 ALTER TABLE `__efmigrationshistory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `eslesmeler`
--

DROP TABLE IF EXISTS `eslesmeler`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `eslesmeler` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `TalepId` int NOT NULL,
  `KaynakId` int NOT NULL,
  `Tarih` datetime(6) NOT NULL DEFAULT '0001-01-01 00:00:00.000000',
  `VerilenMiktar` int NOT NULL DEFAULT '0',
  PRIMARY KEY (`Id`),
  KEY `IX_Eslesmeler_KaynakId` (`KaynakId`),
  KEY `IX_Eslesmeler_TalepId` (`TalepId`),
  CONSTRAINT `FK_Eslesmeler_Kaynaklar_KaynakId` FOREIGN KEY (`KaynakId`) REFERENCES `kaynaklar` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_Eslesmeler_Talepler_TalepId` FOREIGN KEY (`TalepId`) REFERENCES `talepler` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `eslesmeler`
--

LOCK TABLES `eslesmeler` WRITE;
/*!40000 ALTER TABLE `eslesmeler` DISABLE KEYS */;
INSERT INTO `eslesmeler` VALUES (2,3,2,'2026-05-13 15:29:51.338556',400),(3,4,3,'2026-05-14 13:05:35.567561',200),(4,5,3,'2026-05-18 21:45:45.106716',50),(5,9,5,'2026-05-18 21:54:33.870952',200),(6,7,3,'2026-05-18 21:54:39.049623',50),(7,6,4,'2026-05-18 21:56:43.450829',100),(8,8,6,'2026-05-19 23:22:36.498881',600),(9,7,7,'2026-05-19 23:33:53.093701',15);
/*!40000 ALTER TABLE `eslesmeler` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `kaynaklar`
--

DROP TABLE IF EXISTS `kaynaklar`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `kaynaklar` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Ad` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  `Tip` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  `Miktar` int NOT NULL,
  `KullanildiMi` tinyint(1) NOT NULL DEFAULT '0',
  `Sehir` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `kaynaklar`
--

LOCK TABLES `kaynaklar` WRITE;
/*!40000 ALTER TABLE `kaynaklar` DISABLE KEYS */;
INSERT INTO `kaynaklar` VALUES (2,'AFAD','Gıda',100,0,'Hatay'),(3,' KızılAY','Çadır',0,1,'Ankara'),(4,' KızılAY','Gıda',200,0,'Bursa'),(5,' KızılAY','Çadır',0,1,'Ankara'),(6,' KızılAY','Su',400,0,'Istanbul'),(7,'AFAD','Çadır',285,0,'Bartın');
/*!40000 ALTER TABLE `kaynaklar` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `talepler`
--

DROP TABLE IF EXISTS `talepler`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `talepler` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Aciklama` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  `Miktar` int NOT NULL,
  `AciliyetSeviyesi` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  `Durum` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  `IhtiyacTuru` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  `Sehir` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `talepler`
--

LOCK TABLES `talepler` WRITE;
/*!40000 ALTER TABLE `talepler` DISABLE KEYS */;
INSERT INTO `talepler` VALUES (3,'yaşanılan deprem sonucundaö kemer köprü mahallesinde 100 tane çadırda kalan aile için acil gıda ihtiyacı var',0,'yüksek','Karşılandı','Gıda','Bartın'),(4,'çok acil çadır ihtiyacı var',0,'yüksek','Karşılandı','Çadır','Bursa'),(5,'Acil',0,'yüksek','Karşılandı','Çadır','Antalya'),(6,'Acil',0,'yüksek','Karşılandı','Gıda','Bursa'),(7,'acil',15,'yüksek','Kısmen Karşılandı','Çadır','Bartın'),(8,'Acil su lazım',0,'yüksek','Karşılandı','su','Aydın'),(9,'aa',0,'yüksek','Karşılandı','Çadır','Bartın'),(10,'acil',400,'yüksek','Bekliyor','su','Istanbul');
/*!40000 ALTER TABLE `talepler` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping events for database 'AfetYardimSistemi'
--

--
-- Dumping routines for database 'AfetYardimSistemi'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-05-20 15:58:59
