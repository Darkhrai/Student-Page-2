"""
link_appeal.py
Links Page 1 (Student Info), Page 2 (Seeking Resolution), and Page 3 (Resolution Sought & Checklist).
"""

import sys
import json
import os
from datetime import datetime

def link_appeal_data(data):
    """
    Combines data from Page 1, Page 2, and Page 3 into a single cohesive appeal package.
    """
    timestamp = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
    
    # 1. Page 1 details
    p1 = data.get("page1", {})
    student_name = p1.get("student_name", "N/A")
    student_id = p1.get("student_id", "N/A")
    student_email = p1.get("student_email", "N/A")
    course = p1.get("course", "N/A")
    instructor = p1.get("instructor", "N/A")
    term = p1.get("term", "N/A")
    year = p1.get("year", "N/A")
    appeal_summary = p1.get("appeal_summary", "N/A")
    
    # 2. Page 2 details (Seeking Resolution)
    p2 = data.get("page2", {})
    step1_name = p2.get("step1_name", "N/A")
    step1_outcome = p2.get("step1_outcome", "N/A")
    step2_name = p2.get("step2_name", "N/A")
    step2_outcome = p2.get("step2_outcome", "N/A")
    step3_name = p2.get("step3_name", "N/A")
    step3_outcome = p2.get("step3_outcome", "N/A")
    
    # 3. Page 3 details (Resolution Sought & Checklist)
    p3 = data.get("page3", {})
    resolution_sought = p3.get("resolution_sought", "N/A")
    attached_file = p3.get("attached_file", "None attached")
    signature = p3.get("signature", "N/A")
    sub_date = p3.get("submission_date", timestamp)
    fee_paid = "Yes" if p3.get("fee_paid") else "No"
    truth_cert = "Verified" if p3.get("truthful", True) else "Unverified"
    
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
Appeal Fee Paid  : {fee_paid}
Truth Affidavit  : {truth_cert}
Digital Signature: {signature}
Submission Date  : {sub_date}
======================================================================
STATUS: Official 3-Page Appeal Successfully Linked and Ready for Panel.
"""
    
    filename = f"Final_Appeal_{student_id}.txt"
    with open(filename, "w", encoding="utf-8") as f:
        f.write(report)
        
    return f"SUCCESS: Python linked all 3 pages for {student_name} (ID: {student_id}).\nFinal Report: '{filename}'."

def main():
    if len(sys.argv) > 1 and os.path.exists(sys.argv[1]):
        with open(sys.argv[1], "r", encoding="utf-8") as f:
            data = json.load(f)
    else:
        print("Running standalone test...")
        data = {
            "page1": {"student_name": "Alex Johnson", "student_id": "S1098234", "course": "CS 101"},
            "page2": {"step1_name": "Dr. Smith", "step1_outcome": "Informal review completed."},
            "page3": {"resolution_sought": "Impartial re-grading of final exam.", "signature": "Alex Johnson"}
        }
    
    result = link_appeal_data(data)
    print(result)

if __name__ == "__main__":
    main()
