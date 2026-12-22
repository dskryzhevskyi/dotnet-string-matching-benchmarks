; StringPerformanceBenchmark.UseListPattern()
; _email is ['a', .., 'm']

; 1. Load the string reference and check for null
mov   rax,[rcx+10]
test  rax,rax
je    short M00_L00

; 2. Require at least two characters
mov   ecx,[rax+8]
cmp   ecx,2
jl    short M00_L00

; 3. Check the first character ('a' = 0x61)
cmp   word ptr [rax+0C],61
jne   short M00_L00

; 4. Check the last character ('m' = 0x6D)
dec   ecx
cmp   word ptr [rax+rcx*2+0C],6D

; 5. Return the comparison result
sete  al
movzx eax,al
ret

M00_L00:
xor   eax,eax
ret
