"""
search_appeal.py
Search engine for submitted appeals, used by the Department Chair and Dean.

The C# program runs it like this:
    python search_appeal.py "<search words>" "<path to Appeals folder>"

It looks at every appeal .json file in the folder, keeps the SUBMITTED ones
that match the search words, and prints the results as JSON for C# to read.
"""

import sys
import os
import json


def search_appeals(query, folder):
    query = query.strip().lower()
    results = []

    for file_name in os.listdir(folder):
        if not file_name.endswith(".json"):
            continue  # skip anything that isn't an appeal file

        path = os.path.join(folder, file_name)
        try:
            with open(path, "r", encoding="utf-8") as f:
                appeal = json.load(f)
        except Exception:
            continue  # skip broken files

        # Only submitted appeals can be searched (drafts are private).
        if not appeal.get("IsSubmitted"):
            continue

        # Search in the student ID, name, course and instructor.
        searchable_text = " ".join([
            str(appeal.get("StudentId", "")),
            str(appeal.get("StudentName", "")),
            str(appeal.get("Course", "")),
            str(appeal.get("Instructor", "")),
        ]).lower()

        # An empty search matches everything ("Show All").
        if query in searchable_text:
            results.append({
                "StudentId": str(appeal.get("StudentId", "")),
                "StudentName": str(appeal.get("StudentName", "")),
                "Course": str(appeal.get("Course", "")),
                "Term": f"{appeal.get('Term', '')} {appeal.get('Year', '')}",
                "Status": "Submitted",
                "Date": str(appeal.get("SubmissionDate", ""))[:10],  # just the yyyy-mm-dd part
                "FilePath": path,
            })

    return results


if __name__ == "__main__":
    search_words = sys.argv[1] if len(sys.argv) > 1 else ""
    appeals_folder = sys.argv[2] if len(sys.argv) > 2 else "Appeals"

    print(json.dumps(search_appeals(search_words, appeals_folder)))
