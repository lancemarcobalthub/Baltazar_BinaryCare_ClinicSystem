-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Mar 15, 2026 at 07:34 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12
SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `cpe2_clinicappointmentsystem2026`
--

-- --------------------------------------------------------

--
-- Table structure for table `appointments`
--

CREATE DATABASE IF NOT EXISTS `cpe2_clinicappointmentsystem2026` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `cpe2_clinicappointmentsystem2026`;

CREATE TABLE `appointments` (
  `appointment_id` int(11) NOT NULL,
  `patient_id` int(11) NOT NULL,
  `doctor_id` int(11) NOT NULL,
  `appointment_date` date NOT NULL,
  `appointment_time` time NOT NULL,
  `status` enum('scheduled','completed','cancelled') DEFAULT 'scheduled',
  `reason` text DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `appointments`
--

INSERT INTO `appointments` (`appointment_id`, `patient_id`, `doctor_id`, `appointment_date`, `appointment_time`, `status`, `reason`, `created_at`, `updated_at`) VALUES
(11, 4, 3, '2026-03-20', '15:00:00', 'completed', 'Heartache', '2026-03-15 06:02:38', '2026-03-15 06:06:54'),
(12, 3, 1, '2026-03-15', '13:00:00', 'completed', '', '2026-03-15 06:09:14', '2026-03-15 06:10:18'),
(13, 4, 2, '2026-03-27', '10:00:00', 'scheduled', 'Ouch', '2026-03-15 06:12:25', '2026-03-15 06:12:25'),
(14, 3, 1, '2026-03-15', '14:12:00', 'cancelled', 'checkup', '2026-03-15 06:13:21', '2026-03-15 06:13:25'),
(15, 4, 3, '2026-03-20', '14:15:00', 'cancelled', 'Regular Checkup', '2026-03-15 06:21:09', '2026-03-15 06:21:42'),
(16, 3, 1, '2026-03-25', '14:45:00', 'cancelled', 'Reg Checkup', '2026-03-15 06:29:38', '2026-03-15 06:31:09');

--
-- Triggers `appointments`
--
DELIMITER $$
CREATE TRIGGER `trg_archive_appointment` AFTER UPDATE ON `appointments` FOR EACH ROW BEGIN

    IF NEW.status IN ('completed','cancelled')
       AND OLD.status <> NEW.status THEN

        INSERT INTO appointments_history
        (
            appointment_id,
            patient_id,
            doctor_id,
            appointment_date,
            appointment_time,
            status,
            reason,
            changed_at,
            action_type
        )
        VALUES
        (
            NEW.appointment_id,
            NEW.patient_id,
            NEW.doctor_id,
            NEW.appointment_date,
            NEW.appointment_time,
            NEW.status,
            NEW.reason,
            NOW(),
            NEW.status
        );

    END IF;

END
$$
DELIMITER ;

-- --------------------------------------------------------

--
-- Table structure for table `appointments_history`
--

CREATE TABLE `appointments_history` (
  `history_id` int(11) NOT NULL,
  `appointment_id` int(11) DEFAULT NULL,
  `patient_id` int(11) DEFAULT NULL,
  `doctor_id` int(11) DEFAULT NULL,
  `appointment_date` date DEFAULT NULL,
  `appointment_time` time DEFAULT NULL,
  `status` enum('scheduled','completed','cancelled') DEFAULT NULL,
  `reason` text DEFAULT NULL,
  `changed_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `action_type` enum('UPDATE','DELETE') DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `appointments_history`
--

INSERT INTO `appointments_history` (`history_id`, `appointment_id`, `patient_id`, `doctor_id`, `appointment_date`, `appointment_time`, `status`, `reason`, `changed_at`, `action_type`) VALUES
(9, 11, 4, 3, '2026-03-20', '15:00:00', 'completed', 'Heartache', '2026-03-15 06:06:54', ''),
(10, 12, 3, 1, '2026-03-15', '13:00:00', 'completed', '', '2026-03-15 06:10:18', ''),
(11, 14, 3, 1, '2026-03-15', '14:12:00', 'cancelled', 'checkup', '2026-03-15 06:13:25', ''),
(12, 15, 4, 3, '2026-03-20', '14:15:00', 'cancelled', 'Regular Checkup', '2026-03-15 06:21:42', ''),
(13, 16, 3, 1, '2026-03-25', '14:45:00', 'cancelled', 'Reg Checkup', '2026-03-15 06:31:09', '');

-- --------------------------------------------------------

--
-- Table structure for table `doctors`
--

CREATE TABLE `doctors` (
  `doctor_id` int(11) NOT NULL,
  `first_name` varchar(50) NOT NULL,
  `last_name` varchar(50) NOT NULL,
  `specialization` varchar(100) DEFAULT NULL,
  `contact_number` varchar(20) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `doctors`
--

INSERT INTO `doctors` (`doctor_id`, `first_name`, `last_name`, `specialization`, `contact_number`, `email`, `created_at`, `updated_at`) VALUES
(1, 'John', 'Doe', 'General Medicine', '09123456789', 'john.doe@clinic.com', '2026-03-07 09:19:43', '2026-03-07 09:19:43'),
(2, 'Ash', 'Doe', 'OB-GYN', '09871524367', 'ashdoe@gmail.com', '2026-03-08 04:29:43', '2026-03-08 04:30:32'),
(3, 'And', 'Doe', 'Heart MD', '09827152647', 'anddoe@gmail.com', '2026-03-08 04:38:04', '2026-03-08 04:38:04');

-- --------------------------------------------------------

--
-- Table structure for table `patients`
--

CREATE TABLE `patients` (
  `patient_id` int(11) NOT NULL,
  `first_name` varchar(50) NOT NULL,
  `last_name` varchar(50) NOT NULL,
  `middle_name` varchar(50) DEFAULT NULL,
  `gender` enum('Male','Female','Other') DEFAULT NULL,
  `birth_date` date DEFAULT NULL,
  `contact_number` varchar(20) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  `address` text DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `patients`
--

INSERT INTO `patients` (`patient_id`, `first_name`, `last_name`, `middle_name`, `gender`, `birth_date`, `contact_number`, `email`, `address`, `created_at`, `updated_at`) VALUES
(1, 'Lance', 'Baltazar', NULL, 'Male', '2005-09-23', '09123456789', 'lancemarcobalt32@gmail.com', NULL, '2026-03-07 09:30:08', '2026-03-07 09:30:08'),
(3, 'Lance', 'Baltazar', NULL, NULL, NULL, '09451608338', 'ah@gmail.com', NULL, '2026-03-14 13:18:52', '2026-03-15 06:05:04'),
(4, 'Ash', 'Ley', NULL, NULL, NULL, '09782465371', 'gma45@abs.com', NULL, '2026-03-15 06:02:08', '2026-03-15 06:02:08');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `user_id` int(11) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `full_name` varchar(100) DEFAULT NULL,
  `role` enum('admin','doctor','patient') DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `doctor_id` int(11) DEFAULT NULL,
  `patient_id` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`user_id`, `username`, `password`, `full_name`, `role`, `created_at`, `updated_at`, `doctor_id`, `patient_id`) VALUES
(1, 'admin', 'admin123', 'System Administrator', 'admin', '2026-03-07 08:23:09', '2026-03-07 09:48:41', 1, 1),
(3, 'johndoe', 'johndoector', 'John Doe', 'doctor', '2026-03-08 03:50:05', '2026-03-08 03:50:05', 1, NULL),
(4, 'ashdoe', 'ashdoector', 'Ash Doe', 'doctor', '2026-03-08 04:29:43', '2026-03-08 04:29:43', 2, NULL),
(5, 'anddoe', 'anddoector', 'And Doe', 'doctor', '2026-03-08 04:38:04', '2026-03-08 04:38:04', 3, NULL),
(6, 'lancemarco', 'lancemarco', 'Lance Baltazar', 'patient', '2026-03-14 13:18:52', '2026-03-15 06:05:32', NULL, 3),
(7, 'ashleychan', 'ashleychan123', 'Ash Ley', 'patient', '2026-03-15 06:02:08', '2026-03-15 06:02:08', NULL, 4);

--
-- Indexes for dumped tables
--

--
-- Indexes for table `appointments`
--
ALTER TABLE `appointments`
  ADD PRIMARY KEY (`appointment_id`),
  ADD KEY `patient_id` (`patient_id`),
  ADD KEY `doctor_id` (`doctor_id`);

--
-- Indexes for table `appointments_history`
--
ALTER TABLE `appointments_history`
  ADD PRIMARY KEY (`history_id`);

--
-- Indexes for table `doctors`
--
ALTER TABLE `doctors`
  ADD PRIMARY KEY (`doctor_id`);

--
-- Indexes for table `patients`
--
ALTER TABLE `patients`
  ADD PRIMARY KEY (`patient_id`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`user_id`),
  ADD UNIQUE KEY `username` (`username`),
  ADD KEY `fk_user_doctor` (`doctor_id`),
  ADD KEY `fk_user_patient` (`patient_id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `appointments`
--
ALTER TABLE `appointments`
  MODIFY `appointment_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT for table `appointments_history`
--
ALTER TABLE `appointments_history`
  MODIFY `history_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `doctors`
--
ALTER TABLE `doctors`
  MODIFY `doctor_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `patients`
--
ALTER TABLE `patients`
  MODIFY `patient_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `user_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `appointments`
--
ALTER TABLE `appointments`
  ADD CONSTRAINT `appointments_ibfk_1` FOREIGN KEY (`patient_id`) REFERENCES `patients` (`patient_id`),
  ADD CONSTRAINT `appointments_ibfk_2` FOREIGN KEY (`doctor_id`) REFERENCES `doctors` (`doctor_id`);

--
-- Constraints for table `users`
--
ALTER TABLE `users`
  ADD CONSTRAINT `fk_user_doctor` FOREIGN KEY (`doctor_id`) REFERENCES `doctors` (`doctor_id`),
  ADD CONSTRAINT `fk_user_patient` FOREIGN KEY (`patient_id`) REFERENCES `patients` (`patient_id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
