"""
search_appeal.py
Python Search Engine for Academic Appeals.
Allows Department Chair and Dean to search submitted appeals by Student ID, Name, Course, or Status.
Returns search results in JSON format for the C# WinForms application.
"""

import sys
import os
import json

def search_appeals(query="", folder="Appeals"):
    """
    Scans appeal JSON files in the specified folder and returns matching records.
    """
    results = []
    
    # Resolve directory path
    if not os.path.isabs(folder):
        base_dir = os.path.dirname(os.path.abspath(__file__))
        folder = os.path.join(base_dir, folder)
        
    if not os.path.exists(folder):
        return results

    q = (query or "").strip().lower()
    match_all = (q == "" or q == "*" or q == "all")

    for filename in os.listdir(folder):
        if not filename.lower().endswith(".json"):
            continue
            
        filepath = os.path.join(folder, filename)
        try:
            with open(filepath, "r", encoding="utf-8") as f:
                data = json.load(f)
                
            student_id = str(data.get("StudentId", "")).strip()
            student_name = str(data.get("StudentName", "")).strip()
            course = str(data.get("Course", "")).strip()
            term = f"{data.get('Term', '')} {data.get('Year', '')}".strip()
            status = str(data.get("Status", "Submitted")).strip()
            if status.lower() == "draft":
                continue

            sub_date = str(data.get("SubmissionDate", ""))[:10]
            summary = str(data.get("AppealSummary", "")).strip()

            # Search condition
            if match_all or (
                q in student_id.lower() or
                q in student_name.lower() or
                q in course.lower() or
                q in status.lower() or
                q in summary.lower()
            ):
                results.append({
                    "StudentId": student_id or "N/A",
                    "StudentName": student_name or "N/A",
                    "Course": course or "N/A",
                    "Term": term or "N/A",
                    "Status": status or "Draft",
                    "Date": sub_date or "N/A",
                    "FilePath": filepath
                })
        except Exception:
            continue

    return results

def main():
    query = sys.argv[1] if len(sys.argv) > 1 else ""
    folder = sys.argv[2] if len(sys.argv) > 2 else "Appeals"

    results = search_appeals(query, folder)
    
    # Output as JSON string for C# to read via stdout
    print(json.dumps(results, indent=2))

if __name__ == "__main__":
    main()
