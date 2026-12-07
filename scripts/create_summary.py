import os
import xml.etree.ElementTree as ET
tree = ET.parse('./TestResults/testResults.trx')
root = tree.getroot()

# for result in root.findall(".//{*}UnitTestResult"):
#     test_split = result.get("testName").split(".", 3)
#     test_name = test_split[3]
#     outcome = result.get("outcome")
#     print(f"{test_name}: {outcome}")

counters = root.find(".//{*}Counters")
if counters is not None:
    total= counters.get("total", 0)
    passed = counters.get("passed", 0)
    failed = counters.get("failed", 0)

# print(f"Total: {total} | Passed: {passed} | Failed: {failed}")

summary_file = os.getenv("GITHUB_STEP_SUMMARY")
if summary_file:
    with open(summary_file, "a") as f:
        f.write("| Test Name | Outcome |\n| --- | --- |\n")
        for result in root.findall(".//{*}UnitTestResult"):
            test_split = result.get("testName").split(".", 3)
            f.write(f"| {test_split[3]} | {result.get('outcome')} |\n")

        f.write(f"Total: {total} | Passed: {passed} | Failed: {failed}\n")