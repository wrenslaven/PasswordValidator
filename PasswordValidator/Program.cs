Console.WriteLine("Please submit your password: ");

string submission = "";
submission = Console.ReadLine();

char[] array_result = new char[submission.Length];
array_result = SubmissionToArray(submission);

string passwordOrError = "";
passwordOrError = ValidatePassword(array_result);

Console.WriteLine(passwordOrError);


char[] SubmissionToArray(string submitted_string)
{
    for(int i = 0; i < submission.Length; i++)
    {
        array_result[i] = submitted_string[i];
    }
    return array_result;
}


static string ValidatePassword(char[] submissionArray)
{
    bool includesUpper = false;
    bool includesLower = false;
    bool includesNumber = false;
    bool includesSpecial = false;
    string errorLog = ""; 
    //Check length
    if(submissionArray.Length < 8)
    {
        errorLog += "Your password is too short (minimum 8 characters). ";
    }
    //Check character types in array
    foreach(char passwordChar in submissionArray)
    {
        if (char.IsUpper(passwordChar))
        {
            includesUpper = true;
        }
        if (char.IsLower(passwordChar))
        {
            includesLower = true;
        }
        if (char.IsNumber(passwordChar))
        {
            includesNumber = true;
        }
        if (char.IsPunctuation(passwordChar) || char.IsSymbol(passwordChar))
        {
            includesSpecial = true;
        }
    }
    // Build the error log if it's needed
    if (includesLower == false)
    {
        errorLog += "Your password needs a lowercase letter. ";
    }
    if (includesUpper == false)
    {
        errorLog += "Your password needs an uppercase letter. ";
    }
    if (includesNumber == false)
    {
        errorLog += "Your password needs a number. ";
    }
    if (includesSpecial == false)
    {
        errorLog += "Your password needs a special character (punctuation or symbol). ";
    }

    // If error log unchanged, the password is valid.
    if (errorLog == "")
    {
        string stringifiedPassword = string.Join("", submissionArray);
        return $"Your password is {stringifiedPassword}";
    }
    else
    {
        return errorLog;
    }
}