# WITHOUT AWAIT 
recives the task object rather than the completed result
# WITH AWAIT
withs async and revieves the operstions result

HOW ASYNS WORKS 

WHEN ASYNC METHODS executes the compilers transform it into state machine .

# EXECUTION FLOW

1.THE async starts 
2.it reaches await 
3.if the awaited operation incomplete the method suspendsm 
4.the calling thread becomes avaliable for ohter work '
4.when the operation completes the methods resumes 
5.The reamioning statemests executes 

# IMP CONCEPTS

1.the compiler generates a state machine to manage execution
2.the methods does not neend to occupy a thread while waiting for async
3.the continuation mayu resume on a diffrent thread depends on enviorment 

# RETURN TYTPES IN ASYNC 

# common mistakes and best practice

INRO TO JASON

#NEUGET LIBRAY
#ASYNC AND JASON IN MODERN APPLICATIONS
How they work together -
1. Applications sends an asynchronous HTTP reueqst
2. server processes request and return a response
3. Resopnse commonly contains JASON Data .
4. Applications reads the response asynchronously
5. jason data is deserialized into c# objects
6. Application usses the resulting objects
# What is client side and server side diffrence ?? -> in terms of internet 
Q->"When we send the request to server then what is response of server ? html

