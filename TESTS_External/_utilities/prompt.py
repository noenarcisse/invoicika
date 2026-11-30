import argparse

import pyperclip

parser = argparse.ArgumentParser()

parser.add_argument("-r", "--role", help="Agent role [qa / dev], default QA", type=str)
parser.add_argument("-tc", "--testcase", help="Test case ID", type=str)
parser.add_argument("-j", "--jira", help="Jira ID", type=int)

args = parser.parse_args()

role : str = args.role
tc : str = args.testcase
j : int = args.jira

prompt = ""

prompt += f"you work as the role: {role.upper()}\n"

if role == "dev" :
    prompt += "you work on a branch named dev/IN-XX-feature-name in your worktree. This branch is based on the branch 'develop'\n"
    if tc != None :
        prompt += f"read the test case TC_{tc.upper()} in SquashTM \n"
    if j != None :
        prompt += f"read the item on JIRA IN-{j}\n"
    prompt += """you need to work on a fix for as a developer. you only work on a dedicated branch for this fix
you commit with proper Conventional commit and you push on your branch.
"""

else :
    prompt += "You work on your branch test-qa-devin in your worktree\n"
    if tc != None :
        prompt += f"Read the test case {tc.upper()} in SquashTM\n"
    if j != None :
        prompt += f"Read the item on JIRA {j}\n"
    prompt+="When working on the implementation of tests, you mark your work with a //devin comment right before the function you've written. If you should create a full file, you mark it with a '//devin' comment at the top."


print(prompt)
pyperclip.copy(prompt)