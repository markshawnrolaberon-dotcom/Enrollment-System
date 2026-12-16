-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 13, 2026 at 10:11 AM
-- Server version: 10.11.19-MariaDB
-- PHP Version: 8.5.13

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `enrolldb`
--

-- --------------------------------------------------------

--
-- Table structure for table `courseslot`
--

CREATE TABLE `courseslot` (
  `No` int(50) NOT NULL,
  `Course` varchar(50) NOT NULL,
  `Total_Slot` varchar(50) NOT NULL,
  `Avail_Slot` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `courseslot`
--

INSERT INTO `courseslot` (`No`, `Course`, `Total_Slot`, `Avail_Slot`) VALUES
(1, 'BS in Information Technology (BSIT)', '50', '50'),
(2, 'BS in Computer Engineering (BSCpE)', '50', '50'),
(3, 'BS in Hospitality Management (BSHM)', '50', '50'),
(4, 'Associate Hospitality Management (AHM)', '50', '50'),
(5, 'BS in Accountancy (BSA)', '50', '50'),
(6, 'BS in Business Administration (BSBA)', '50', '50'),
(7, 'BS in Elementary Education (BSeD)', '50', '50'),
(8, 'BS in Secondary Education (BSeD)', '50', '50');

-- --------------------------------------------------------

--
-- Table structure for table `login`
--

CREATE TABLE `login` (
  `ID` int(50) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(50) NOT NULL,
  `Roles` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `login`
--

INSERT INTO `login` (`ID`, `username`, `password`, `Roles`) VALUES
(1, 'slacstudent', 'slacstudent123', 'student'),
(2, 'slacadmin', 'slacadmin123', 'admin'),
(3, 'slacsuperadmin', 'slacsuperadmin123', 'superadmin');

-- --------------------------------------------------------

--
-- Table structure for table `studentdata`
--

CREATE TABLE `studentdata` (
  `ID` int(50) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Address` varchar(50) NOT NULL,
  `BirthDate` varchar(50) NOT NULL,
  `BirthPlace` varchar(50) NOT NULL,
  `Contact` varchar(50) NOT NULL,
  `Gender` varchar(50) NOT NULL,
  `Civil_Status` varchar(50) NOT NULL,
  `Citizenship` varchar(50) NOT NULL,
  `Elementary` varchar(50) NOT NULL,
  `Elem_Graduated` varchar(50) NOT NULL,
  `JuniorHigh` varchar(50) NOT NULL,
  `JHS_Graduated` varchar(50) NOT NULL,
  `SeniorHigh` varchar(50) NOT NULL,
  `SHS_Graduated` varchar(50) NOT NULL,
  `Course` varchar(50) NOT NULL,
  `Requirements` varchar(50) NOT NULL,
  `Status` varchar(50) NOT NULL DEFAULT 'Pending'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `courseslot`
--
ALTER TABLE `courseslot`
  ADD PRIMARY KEY (`No`);

--
-- Indexes for table `login`
--
ALTER TABLE `login`
  ADD PRIMARY KEY (`ID`);

--
-- Indexes for table `studentdata`
--
ALTER TABLE `studentdata`
  ADD PRIMARY KEY (`ID`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `courseslot`
--
ALTER TABLE `courseslot`
  MODIFY `No` int(50) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `login`
--
ALTER TABLE `login`
  MODIFY `ID` int(50) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `studentdata`
--
ALTER TABLE `studentdata`
  MODIFY `ID` int(50) NOT NULL AUTO_INCREMENT;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
