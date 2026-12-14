#!/usr/bin/python3

import re
import math

#data = "data"
data = "example"


functions = []      # exponent, delta, less than, greater than

for i, line in enumerate(open(data).read().splitlines()):
    m = re.search(r"acc = ([-+0-9]*) - acc", line)
    if m:
        exp = -1
        delta = int(m[1])

    m = re.search(r"acc = acc \+ ([-+0-9]*)", line)
    if m:
        exp = 1
        delta = int(m[1])

    new_values = []

    m = re.search(r"if acc (.) ([-+0-9]*)", line)
    if not m:
        functions.append((exp, delta, None, None))
    else:
        split = int(m[2])
        if m[1] == "<":
            functions.append((exp, delta, split, None))
        else:
            functions.append((exp, delta, None, split))



cache = dict()      # start, end, funclevel
def find_value(start, end, target, i):
    state = tuple([start, end, i])
    try:
        return cache[state]
    except KeyError:
        pass

    retval = 0

    if i == len(functions):
        a, b = sorted([start, end])
        if a <= target <= b:
            retval = 1

    else:
        exp, delta, lt, gt = functions[i]

        if not lt and not gt:
            retval = find_value(start*exp + delta, end*exp + delta, target, i+1)

        start, end = sorted([start, end])

        if lt:
            split = lt

            if split <= start:
                retval += find_value(start, end, target, i+1)
            elif start < split <= end:
                retval += find_value(start * exp + delta, (split-1) * exp + delta, target, i+1)
                retval += find_value(split, end, target, i+1)
            elif end < split:
                retval += find_value(start * exp + delta, end * exp + delta, target, i+1)

        if gt:
            split = gt

            if split < start:
                retval += find_value(start * exp + delta, end * exp + delta, target, i+1)
            elif start <= split < end:
                retval += find_value(start, split, target, i+1)
                retval += find_value((split+1) * exp + delta, end * exp + delta, target, i+1)
            elif end <= split:
                retval += find_value(start, end, target, i+1)

    cache[state] = retval
    return retval


print(find_value(-math.inf, math.inf, 2026, 0))