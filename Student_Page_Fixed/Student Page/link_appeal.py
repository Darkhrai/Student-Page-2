"""
link_appeal.py
Links Page 1 (Student Info), Page 2 (Seeking Resolution), and Page 3 (Resolution Sought & Checklist).
"""

import sys
import json
import os
from datetime import datetime

def link_appeal_data(data, output_dir=None):
    """
    Combines data from Page 1, Page 2, and Page 3 into a single cohesive appeal package.
    """
    timestamp = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
    
    # 1. Page 1 details (supports flat AppealRecord and nested format)
    p1 = data.get("page1", {})
    student_name = data.get("StudentName") or p1.get("student_name", "N/A")
    student_id = data.get("StudentId") or p1.get("student_id", "N/A")
    student_email = data.get("StudentEmail") or p1.get("student_email", "N/A")
    course = data.get("Course") or p1.get("course", "N/A")
    instructor = data.get("Instructor") or p1.get("instructor", "N/A")
    term = data.get("Term") or p1.get("term", "N/A")
    year = data.get("Year") or p1.get("year", "N/A")
    appeal_summary = data.get("AppealSummary") or p1.get("appeal_summary", "N/A")
    
    # 2. Page 2 details (Seeking Resolution)
    p2 = data.get("page2", {})
    step1_name = data.get("Step1Name") or p2.get("step1_name", "N/A")
    step1_outcome = data.get("Step1Outcome") or p2.get("step1_outcome", "N/A")
    step2_name = data.get("Step2Name") or p2.get("step2_name", "N/A")
    step2_outcome = data.get("Step2Outcome") or p2.get("step2_outcome", "N/A")
    step3_name = data.get("Step3Name") or p2.get("step3_name", "N/A")
    step3_outcome = data.get("Step3Outcome") or p2.get("step3_outcome", "N/A")
    
    # 3. Page 3 details (Resolution Sought & Checklist)
    p3 = data.get("page3", {})
    resolution_sought = data.get("ResolutionSought") or p3.get("resolution_sought", "N/A")
    attached_file = data.get("AttachedFile") or p3.get("attached_file", "None attached")
    signature = data.get("Signature") or p3.get("signature", "N/A")
    sub_date = data.get("SubmissionDate") or p3.get("submission_date", timestamp)
    fee_paid = "Yes" if (data.get("FeePaid") or p3.get("fee_paid")) else "No"
    truth_val = data["TruthfulCertified"] if "TruthfulCertified" in data else p3.get("truthful", False)
    truth_cert = "Verified" if truth_val else "Unverified"
    attempted = "Yes" if data.get("AttemptedResolution") else "No"
    outcome_identified = "Yes" if data.get("OutcomeIdentified") else "No"
    
    # Format the combined report
    report = f"""======================================================================
              OFFICIAL COMPLETE STUDENT ACADEMIC APPEAL PACKAGE
======================================================================
Processed by Python Linker: {timestamp}

[PAGE 1: STUDENT & COURSE INFORMATION]
----------------------------------------------------------------------
Student Name    : {student_name}
Student ID      : {student_id}
Email           : {student_email}
Course          : {course}
Instructor      : {instructor}
Academic Term   : {term} {year}

[PAGE 1: SUMMARY OF APPEAL]
----------------------------------------------------------------------
{appeal_summary}

[PAGE 2: SEEKING RESOLUTION (PRIOR ATTEMPTS)]
----------------------------------------------------------------------
* Step 1 - Instructor/Faculty:
  Contacted : {step1_name}
  Outcome   : {step1_outcome}

* Step 2 - Department Chair:
  Contacted : {step2_name}
  Outcome   : {step2_outcome}

* Step 3 - Dean or Designate:
  Contacted : {step3_name}
  Outcome   : {step3_outcome}

[PAGE 3: RESOLUTION SOUGHT]
----------------------------------------------------------------------
Remedy Requested : {resolution_sought}
Attachments      : {attached_file}

[PAGE 3: SUBMISSION CHECKLIST & SIGNATURE]
----------------------------------------------------------------------
Tried Resolving  : {attempted}
Outcome Stated   : {outcome_identified}
Appeal Fee Paid  : {fee_paid}
Truth Affidavit  : {truth_cert}
Digital Signature: {signature}
Submission Date  : {sub_date}
======================================================================
STATUS: Official 3-Page Appeal Successfully Linked and Ready for Panel.
"""
    
    if output_dir and os.path.exists(output_dir):
        filepath = os.path.join(output_dir, f"Final_Appeal_{student_id}.txt")
    else:
        filepath = f"Final_Appeal_{student_id}.txt"

    with open(filepath, "w", encoding="utf-8") as f:
        f.write(report)
        
    return f"SUCCESS: Python linked all 3 pages for {student_name} (ID: {student_id}).\nFinal Report: '{filepath}'."

def main():
    output_dir = None
    if len(sys.argv) > 1 and os.path.exists(sys.argv[1]):
        json_file = sys.argv[1]
        output_dir = os.path.dirname(os.path.abspath(json_file))
        with open(json_file, "r", encoding="utf-8") as f:
            data = json.load(f)
    else:
        print("Running standalone test...")
        data = {
            "StudentName": "Alex Johnson",
            "StudentId": "S1098234",
            "Course": "CS 101 - Intro to Programming",
            "Instructor": "Dr. Jane Smith",
            "Term": "Fall",
            "Year": 2026,
            "AppealSummary": "Requesting impartial re-grading of Final Project due to rubric discrepancies.",
            "Step1Name": "Dr. Jane Smith",
            "Step1Outcome": "Discussed grading criteria via email. Advised to consult Chair.",
            "Step2Name": "Prof. Robert Davis",
            "Step2Outcome": "Department chair reviewed email trail and advised filing formal appeal.",
            "Step3Name": "Dean Sarah Connor",
            "Step3Outcome": "Awaiting hearing panel schedule.",
            "ResolutionSought": "Impartial re-grading of question 4 on final exam.",
            "Signature": "Alex Johnson"
        }
    
    result = link_appeal_data(data, output_dir)
    print(result)

if __name__ == "__main__":
    main()
