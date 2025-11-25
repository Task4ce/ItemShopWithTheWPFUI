
record Item(int Cost, string Name)
{
    public override string ToString()
    {
        return $" \"{Name}\" costs {Cost}$";
    }
}
