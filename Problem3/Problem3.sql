-- SQLite

SELECT c.ConsultationDate, 
(c.ConsultationLength / d.TimeOfConsultations) * d.AmountCharged + COALESCE(SUM(s.DiagnosesFee),0) AS EachConsultationCost
FROM Consultation c
INNER JOIN Doctor d ON c.DoctorId = d.DoctorId
LEFT JOIN ConsultationDiagnoses t ON c.ConsultationId = t.ConsultationId
LEFT JOIN Diagnoses s ON t.DiagnosesId = s.DiagnosesId
WHERE c.PatientId = 1
AND c.ConsultationDate >= '2026-11-01' AND c.ConsultationDate < '2026-12-01'
GROUP BY c.ConsultationId