"""
link_appeal.py
Links Page 1 (Student Info), Page 2 (Seeking Resolution) and Page 3 (Resolution Sought & Checklist)
into one complete text report.

The C# program runs it after the student submits:
    python link_appeal.py "<path to the submitted appeal .json>"

It writes Final_Appeal_<StudentId>.txt in the same folder as the .json file.
"""

import sys
import os
import json
from datetime import datetime


def yes_no(value):
    return "Yes" if value else "No"


def link_appeal_data(appeal, output_folder):
    a = appeal  # short name
    now = datetime.now().strftime("%Y-%m-%d %H:%M:%S")

    report = f"""======================================================================
              OFFICIAL COMPLETE STUDENT ACADEMIC APPEAL PACKAGE
======================================================================
Processed by Python Linker: {now}

[PAGE 1: STUDENT & COURSE INFORMATION]
----------------------------------------------------------------------
Student Name    : {a.get("StudentName", "")}
Student ID      : {a.get("StudentId", "")}
Email           : {a.get("StudentEmail", "")}
Course          : {a.get("Course", "")}
Instructor      : {a.get("Instructor", "")}
Academic Term   : {a.get("Term", "")} {a.get("Year", "")}

[PAGE 1: SUMMARY OF APPEAL]
----------------------------------------------------------------------
{a.get("AppealSummary", "")}

[PAGE 2: SEEKING RESOLUTION (PRIOR ATTEMPTS)]
----------------------------------------------------------------------
* Step 1 - Instructor/Faculty:
  Contacted : {a.get("Step1Name", "")}
  Outcome   : {a.get("Step1Outcome", "")}

* Step 2 - Department Chair:
  Contacted : {a.get("Step2Name", "")}
  Outcome   : {a.get("Step2Outcome", "")}

* Step 3 - Dean or Designate:
  Contacted : {a.get("Step3Name", "")}
  Outcome   : {a.get("Step3Outcome", "")}

[PAGE 3: RESOLUTION SOUGHT]
----------------------------------------------------------------------
Remedy Requested : {a.get("ResolutionSought", "")}
Attachments      : {a.get("AttachedFile", "") or "None attached"}

[PAGE 3: SUBMISSION CHECKLIST & SIGNATURE]
----------------------------------------------------------------------
Tried Resolving  : {yes_no(a.get("AttemptedResolution"))}
Outcome Stated   : {yes_no(a.get("OutcomeIdentified"))}
Truthful         : {yes_no(a.get("TruthfulCertified"))}
Appeal Fee Paid  : {yes_no(a.get("FeePaid"))}
Digital Signature: {a.get("Signature", "")}
Submission Date  : {str(a.get("SubmissionDate", ""))[:10]}
======================================================================
STATUS: Official 3-Page Appeal Successfully Linked and Ready for Panel.
"""

    file_path = os.path.join(output_folder, f"Final_Appeal_{a.get('StudentId', 'Unknown')}.txt")
    with open(file_path, "w", encoding="utf-8") as f:
        f.write(report)
    return file_path


if __name__ == "__main__":
    json_path = sys.argv[1]
    with open(json_path, "r", encoding="utf-8") as f:
        appeal = json.load(f)

    report_path = link_appeal_data(appeal, os.path.dirname(os.path.abspath(json_path)))
    print(f"SUCCESS: report written to {report_path}")
